using System.ComponentModel.DataAnnotations;
using TimeZone.Application.DTOs.Dashboard;
using TimeZone.Application.DTOs.Inventory;

namespace TimeZone.Web.ViewModels.Admin;

public class InventoryIndexViewModel
{
    public IReadOnlyList<LowStockDto> LowStock { get; set; } = Array.Empty<LowStockDto>();
    public StockFormViewModel Form { get; set; } = new();
}

public class StockFormViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Please enter a valid product ID.")]
    [Display(Name = "Product ID")]
    public int ProductId { get; set; }

    [Display(Name = "Quantity")]
    public int Quantity { get; set; }

    [StringLength(250)]
    [Display(Name = "Note")]
    public string? Note { get; set; }
}

public class StockHistoryViewModel
{
    public int ProductId { get; set; }
    public string? ProductName { get; set; }
    public IReadOnlyList<StockMovementDto> Movements { get; set; } = Array.Empty<StockMovementDto>();
    public int NetChange => Movements.Sum(m => m.QuantityChange);
}