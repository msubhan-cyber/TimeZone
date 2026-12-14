using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TimeZone.Application.DTOs.Users;
using TimeZone.Application.Interfaces.Services;
using TimeZone.Web.Extensions;

namespace TimeZone.Web.Controllers;

[Authorize]
public class ProfileController : Controller
{
    private readonly ICustomerService _customerService;

    public ProfileController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    // ---------- Profile ----------

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var profile = await _customerService.GetProfileAsync(User.GetUserId());
        if (profile is null)
            return NotFound();
        return View(profile);
    }

    [HttpGet]
    public async Task<IActionResult> Edit()
    {
        var profile = await _customerService.GetProfileAsync(User.GetUserId());
        if (profile is null)
            return NotFound();
        return View(profile);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string fullName, string? phoneNumber)
    {
        var result = await _customerService.UpdateProfileAsync(User.GetUserId(), fullName, phoneNumber);
        if (!result.Succeeded)
        {
            TempData["Error"] = result.Error;
            return RedirectToAction(nameof(Edit));
        }

        TempData["Success"] = "Profile updated.";
        return RedirectToAction(nameof(Index));
    }

    // ---------- Addresses ----------

    [HttpGet]
    public async Task<IActionResult> Addresses()
    {
        var profile = await _customerService.GetProfileAsync(User.GetUserId());
        if (profile is null)
            return NotFound();
        return View(profile.Addresses);
    }

    [HttpGet]
    public IActionResult AddAddress() => View(new AddressDto(0, "", "", "", "", null, null, false));

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddAddress(AddressDto model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await _customerService.AddAddressAsync(User.GetUserId(), model);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Could not add address.");
            return View(model);
        }

        TempData["Success"] = "Address added.";
        return RedirectToAction(nameof(Addresses));
    }

    [HttpGet]
    public async Task<IActionResult> EditAddress(int id)
    {
        var profile = await _customerService.GetProfileAsync(User.GetUserId());
        var address = profile?.Addresses.FirstOrDefault(a => a.Id == id);
        if (address is null)
            return NotFound();
        return View(address);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditAddress(AddressDto model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await _customerService.UpdateAddressAsync(User.GetUserId(), model);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Could not update address.");
            return View(model);
        }

        TempData["Success"] = "Address updated.";
        return RedirectToAction(nameof(Addresses));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAddress(int id)
    {
        var result = await _customerService.DeleteAddressAsync(User.GetUserId(), id);
        if (result.Succeeded)
            TempData["Success"] = "Address deleted.";
        else
            TempData["Error"] = result.Error;

        return RedirectToAction(nameof(Addresses));
    }
}