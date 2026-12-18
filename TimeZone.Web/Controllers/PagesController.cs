using System.Net;
using Microsoft.AspNetCore.Mvc;
using TimeZone.Application.Interfaces.Services;
using TimeZone.Web.ViewModels.Pages;

namespace TimeZone.Web.Controllers;

public class PagesController : Controller
{
    private static readonly string[] Subjects =
    {
        "Order enquiry",
        "Product question",
        "Payment issue",
        "Return or refund",
        "Warranty claim",
        "Other"
    };

    private readonly IEmailService _emailService;
    private readonly IConfiguration _configuration;
    private readonly ILogger<PagesController> _logger;

    public PagesController(IEmailService emailService, IConfiguration configuration, ILogger<PagesController> logger)
    {
        _emailService = emailService;
        _configuration = configuration;
        _logger = logger;
    }

    private string StoreEmail =>
        _configuration["Store:ContactEmail"]
        ?? _configuration["Email:From"]
        ?? "support@timezone.pk";

    public IActionResult About()
    {
        return View();
    }

    [HttpGet]
    public IActionResult Contact()
    {
        PrepareContact();
        return View(new ContactViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Contact(ContactViewModel model)
    {
        if (!Subjects.Contains(model.Subject))
            ModelState.AddModelError(nameof(model.Subject), "Please choose a subject.");

        if (!ModelState.IsValid)
        {
            PrepareContact();
            return View(model);
        }

        var body =
            "<h2>New contact message</h2>" +
            $"<p><strong>Name:</strong> {WebUtility.HtmlEncode(model.Name)}</p>" +
            $"<p><strong>Email:</strong> {WebUtility.HtmlEncode(model.Email)}</p>" +
            $"<p><strong>Phone:</strong> {WebUtility.HtmlEncode(model.Phone ?? "-")}</p>" +
            $"<p><strong>Subject:</strong> {WebUtility.HtmlEncode(model.Subject)}</p>" +
            $"<p><strong>Order number:</strong> {WebUtility.HtmlEncode(model.OrderNumber ?? "-")}</p>" +
            $"<p><strong>Message:</strong><br />{WebUtility.HtmlEncode(model.Message).Replace("\n", "<br />")}</p>";

        try
        {
            await _emailService.SendAsync(StoreEmail, $"Contact form: {model.Subject}", body);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Contact form email could not be sent.");
            ModelState.AddModelError(string.Empty, "Sorry, we could not send your message right now. Please try again in a few minutes.");
            PrepareContact();
            return View(model);
        }

        TempData["Success"] = "Thank you! Your message has been sent. Our team will reply within one working day.";
        return RedirectToAction(nameof(Contact));
    }

    public IActionResult Faq()
    {
        return View();
    }

    public IActionResult Terms()
    {
        return View();
    }

    private void PrepareContact()
    {
        ViewData["Subjects"] = Subjects;
        ViewData["StoreEmail"] = StoreEmail;
        ViewData["StorePhone"] = _configuration["Store:Phone"];
        ViewData["StoreAddress"] = _configuration["Store:Address"];
    }
}
