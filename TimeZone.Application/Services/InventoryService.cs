using TimeZone.Application.Common;
using TimeZone.Application.DTOs.Dashboard;
using TimeZone.Application.DTOs.Inventory;
using TimeZone.Application.Interfaces.Repositories;
using TimeZone.Application.Interfaces.Services;

namespace TimeZone.Application.Services;

public class InventoryService : IInventoryService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly StoreSettings _settings;

    public InventoryService(IUnitOfWork unitOfWork, StoreSettings settings)
    {
        _unitOfWork = unitOfWork;
        _settings = settings;
    }

    public Task<Result> AddStockAsync(int productId, int quantity, string? note = null, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<Result> AdjustStockAsync(int productId, int quantityChange, string note, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<IReadOnlyList<LowStockDto>> GetLowStockAsync(CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<IReadOnlyList<StockMovementDto>> GetHistoryAsync(int productId, CancellationToken ct = default)
        => throw new NotImplementedException();
}