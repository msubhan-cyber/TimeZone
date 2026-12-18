using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TimeZone.Application.Common;
using TimeZone.Domain.Constants;
using TimeZone.Web.ViewModels.Admin;

namespace TimeZone.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = RoleNames.Admin)]
public class StoreSettingsController : Controller
{
    private static readonly object FileLock = new();

    private readonly StoreSettings _settings;
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<StoreSettingsController> _logger;

    public StoreSettingsController(StoreSettings settings, IWebHostEnvironment environment, ILogger<StoreSettingsController> logger)
    {
        _settings = settings;
        _environment = environment;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var model = new StoreSettingsViewModel
        {
            DeliveryCharge = _settings.DeliveryCharge,
            ReturnPeriodDays = _settings.ReturnPeriodDays,
            DefaultLowStockThreshold = _settings.DefaultLowStockThreshold
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Index(StoreSettingsViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        try
        {
            var folder = Path.Combine(_environment.ContentRootPath, "App_Data");
            Directory.CreateDirectory(folder);

            var json = JsonSerializer.Serialize(
                new Dictionary<string, object>
                {
                    [StoreSettings.SectionName] = new
                    {
                        model.DeliveryCharge,
                        model.ReturnPeriodDays,
                        model.DefaultLowStockThreshold
                    }
                },
                new JsonSerializerOptions { WriteIndented = true });

            lock (FileLock)
            {
                System.IO.File.WriteAllText(Path.Combine(folder, "store-settings.json"), json);

                _settings.DeliveryCharge = model.DeliveryCharge;
                _settings.ReturnPeriodDays = model.ReturnPeriodDays;
                _settings.DefaultLowStockThreshold = model.DefaultLowStockThreshold;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Store settings could not be saved.");
            ModelState.AddModelError(string.Empty, "Settings could not be saved. Please try again.");
            return View(model);
        }

        TempData["Success"] = "Store settings saved. New orders will use these values.";
        return RedirectToAction(nameof(Index));
    }
}
