using System.Net;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using TimeZone.Application.Interfaces.Services;
using TimeZone.Domain.Constants;
using TimeZone.Domain.Entities.Identity;
using TimeZone.Web.Extensions;
using TimeZone.Web.ViewModels.Checkout;

namespace TimeZone.Web.Controllers;

public class CheckoutController : Controller
{
    private readonly ICartService _cartService;
    private readonly IOrderService _orderService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IEmailService _emailService;
    private readonly ILogger<CheckoutController> _logger;

    public CheckoutController(
        ICartService cartService,
        IOrderService orderService,
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IEmailService emailService,
        ILogger<CheckoutController> logger)
    {
        _cartService = cartService;
        _orderService = orderService;
        _userManager = userManager;
        _signInManager = signInManager;
        _emailService = emailService;
        _logger = logger;
    }

    private bool IsGuest => User.Identity?.IsAuthenticated != true;

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        if (!IsGuest && !User.IsInRole(RoleNames.Customer))
            return Forbid();

        var cart = IsGuest
            ? await _cartService.GetGuestCartAsync(GuestCartCookie.Read(HttpContext), ct)
            : await GetCustomerCartAsync(ct);

        if (cart.IsEmpty)
        {
            TempData["Error"] = "Your cart is empty.";
            return RedirectToAction("Index", "Cart");
        }

        if (cart.HasStockIssues)
        {
            TempData["Error"] = "Please update the items that are out of stock before checkout.";
            return RedirectToAction("Index", "Cart");
        }

        return View(new CheckoutViewModel { Cart = cart, IsGuest = IsGuest });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(CheckoutViewModel model, CancellationToken ct)
    {
        if (!IsGuest && !User.IsInRole(RoleNames.Customer))
            return Forbid();

        string userId;
        ApplicationUser? newGuest = null;

        if (IsGuest)
        {
            var lines = GuestCartCookie.Read(HttpContext);
            var guestCart = await _cartService.GetGuestCartAsync(lines, ct);

            if (guestCart.IsEmpty)
            {
                TempData["Error"] = "Your cart is empty.";
                return RedirectToAction("Index", "Cart");
            }

            if (guestCart.HasStockIssues)
            {
                TempData["Error"] = "Please update the items that are out of stock before checkout.";
                return RedirectToAction("Index", "Cart");
            }

            model.Cart = guestCart;
            model.IsGuest = true;

            if (string.IsNullOrWhiteSpace(model.GuestEmail))
                ModelState.AddModelError(nameof(model.GuestEmail), "Please enter your email address.");

            if (!ModelState.IsValid)
                return View(model);

            var email = model.GuestEmail!.Trim();

            if (await _userManager.FindByEmailAsync(email) is not null)
            {
                ModelState.AddModelError(nameof(model.GuestEmail), "An account with this email already exists. Please log in to place your order.");
                ViewData["ShowLoginLink"] = true;
                return View(model);
            }

            newGuest = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FullName = model.ShipName.Trim(),
                PhoneNumber = model.ShipPhone.Trim(),
                IsActive = true
            };

            var created = await _userManager.CreateAsync(newGuest);
            if (!created.Succeeded)
            {
                foreach (var error in created.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);

                return View(model);
            }

            await _userManager.AddToRoleAsync(newGuest, RoleNames.Customer);
            await _cartService.MergeGuestCartAsync(newGuest.Id, lines, ct);
            GuestCartCookie.Clear(HttpContext);
            await _signInManager.SignInAsync(newGuest, isPersistent: false);

            userId = newGuest.Id;
        }
        else
        {
            userId = User.GetUserId();

            if (!ModelState.IsValid)
            {
                model.Cart = await _cartService.GetCartAsync(userId, ct);
                if (model.Cart.IsEmpty)
                    return RedirectToAction("Index", "Cart");

                return View(model);
            }
        }

        var result = await _orderService.PlaceOrderAsync(userId, model.ToDto(), Request.PaymentUrls(), ct);

        if (!result.Succeeded || result.Value is null)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Something went wrong. Please try again.");
            model.IsGuest = false;
            model.Cart = await _cartService.GetCartAsync(userId, ct);
            if (model.Cart.IsEmpty)
                return RedirectToAction("Index", "Cart");

            return View(model);
        }

        var placed = result.Value;

        if (newGuest is not null)
            await SendGuestWelcomeAsync(newGuest, placed.OrderNumber);

        if (placed.PaymentUrl is not null)
            return Redirect(placed.PaymentUrl);

        TempData[placed.Message.Contains("could not", StringComparison.OrdinalIgnoreCase) ? "Warning" : "Success"] = placed.Message;
        return RedirectToAction(nameof(Confirmation), new { id = placed.OrderId });
    }

    [HttpGet]
    [Authorize(Roles = RoleNames.Customer)]
    public async Task<IActionResult> PaymentReturn(int id, CancellationToken ct)
    {
        var result = await _orderService.ConfirmMyOrderPaymentAsync(User.GetUserId(), id, ct);

        if (result.Succeeded)
            TempData["Success"] = "Payment successful. Your order has been confirmed.";
        else
            TempData["Warning"] = $"{result.Error} If you have paid, your order will be confirmed in a moment.";

        return RedirectToAction(nameof(Confirmation), new { id });
    }

    [HttpGet]
    [Authorize(Roles = RoleNames.Customer)]
    public IActionResult PaymentCancelled(int id)
    {
        TempData["Warning"] = "Payment was cancelled. Your order is saved, you can pay from this page.";
        return RedirectToAction("Details", "Orders", new { id });
    }

    [HttpGet]
    [Authorize(Roles = RoleNames.Customer)]
    public async Task<IActionResult> Confirmation(int id, CancellationToken ct)
    {
        var order = await _orderService.GetMyOrderAsync(User.GetUserId(), id, ct);
        if (order is null)
            return NotFound();

        return View(order);
    }

    private async Task<global::TimeZone.Application.DTOs.Carts.CartDto> GetCustomerCartAsync(CancellationToken ct)
    {
        var userId = User.GetUserId();
        var lines = GuestCartCookie.Read(HttpContext);

        if (lines.Count > 0)
        {
            await _cartService.MergeGuestCartAsync(userId, lines, ct);
            GuestCartCookie.Clear(HttpContext);
        }

        return await _cartService.GetCartAsync(userId, ct);
    }

    private async Task SendGuestWelcomeAsync(ApplicationUser user, string orderNumber)
    {
        try
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

            var link = Url.Action(
                "ResetPassword",
                "Account",
                new { email = user.Email, token = encodedToken },
                Request.Scheme);

            await _emailService.SendAsync(
                user.Email!,
                $"Your TimeZone order {orderNumber}",
                $"<p>Hello {WebUtility.HtmlEncode(user.FullName)},</p>" +
                $"<p>Thank you for your order <strong>{WebUtility.HtmlEncode(orderNumber)}</strong>.</p>" +
                $"<p>We created a TimeZone account for this email so you can track your order, request returns and view your warranty. " +
                $"<a href=\"{link}\">Set your password here</a> to log in next time.</p>");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Guest welcome email could not be sent for order {OrderNumber}.", orderNumber);
        }
    }
}
