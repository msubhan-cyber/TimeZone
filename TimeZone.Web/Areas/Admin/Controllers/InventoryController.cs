using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TimeZone.Application.Interfaces.Services;
using TimeZone.Domain.Constants;
using TimeZone.Web.ViewModels.Admin;

namespace TimeZone.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = RoleNames.Admin)]
public class InventoryController : Controller
{
    private readonly IInventoryService _inventoryService;

    public InventoryController(IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(int? productId, CancellationToken ct)
    {
        var model = new InventoryIndexViewModel
        {
            LowStock = await _inventoryService.GetLowStockAsync(ct),
            Form = new StockFormViewModel { ProductId = productId ?? 0, Quantity = 1 }
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddStock([Bind(Prefix = "Form")] StockFormViewModel form, CancellationToken ct)
    {
        if (!ModelState.IsValid || form.Quantity < 1)
        {
            TempData["Error"] = form.Quantity < 1 ? "Quantity must be at least 1." : "Please enter a valid product ID.";
            return RedirectToAction(nameof(Index), new { productId = form.ProductId });
        }

        var result = await _inventoryService.AddStockAsync(form.ProductId, form.Quantity, form.Note, ct);

        if (result.Succeeded)
            TempData["Success"] = $"Added {form.Quantity} units to product #{form.ProductId}.";
        else
            TempData["Error"] = result.Error;

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Adjust([Bind(Prefix = "Form")] StockFormViewModel form, CancellationToken ct)
    {
        if (!ModelState.IsValid || form.Quantity == 0 || string.IsNullOrWhiteSpace(form.Note))
        {
            TempData["Error"] = "For an adjustment, enter a non-zero quantity (use minus for removing) and a note.";
            return RedirectToAction(nameof(Index), new { productId = form.ProductId });
        }

        var result = await _inventoryService.AdjustStockAsync(form.ProductId, form.Quantity, form.Note.Trim(), ct);

        if (result.Succeeded)
            TempData["Success"] = $"Stock of product #{form.ProductId} adjusted by {form.Quantity:+#;-#}.";
        else
            TempData["Error"] = result.Error;

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> History(int id, string? name, CancellationToken ct)
    {
        var model = new StockHistoryViewModel
        {
            ProductId = id,
            ProductName = name,
            Movements = await _inventoryService.GetHistoryAsync(id, ct)
        };

        return View(model);
    }
}