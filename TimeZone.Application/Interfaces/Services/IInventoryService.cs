using TimeZone.Application.Common;
using TimeZone.Application.DTOs.Dashboard;
using TimeZone.Application.DTOs.Inventory;

namespace TimeZone.Application.Interfaces.Services;

public interface IInventoryService
{
    Task<Result> AddStockAsync(int productId, int quantity, string? note = null, CancellationToken ct = default);
    Task<Result> AdjustStockAsync(int productId, int quantityChange, string note, CancellationToken ct = default);
    Task<IReadOnlyList<LowStockDto>> GetLowStockAsync(CancellationToken ct = default);
    Task<IReadOnlyList<StockMovementDto>> GetHistoryAsync(int productId, CancellationToken ct = default);
}