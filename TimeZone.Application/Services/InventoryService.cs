using TimeZone.Application.Common;
using TimeZone.Application.DTOs.Dashboard;
using TimeZone.Application.DTOs.Inventory;
using TimeZone.Application.Interfaces.Repositories;
using TimeZone.Application.Interfaces.Services;
using TimeZone.Domain.Entities.Catalog;
using TimeZone.Domain.Enums;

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

    public async Task<Result> AddStockAsync(int productId, int quantity, string? note = null, CancellationToken ct = default)
    {
        if (quantity < 1)
            return Result.Failure("Quantity must be at least 1.");

        var product = await _unitOfWork.Repository<Product>().GetByIdAsync(productId, ct);
        if (product is null)
            return Result.Failure("Product not found.");

        product.StockQuantity += quantity;
        product.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.Repository<StockMovement>().AddAsync(new StockMovement
        {
            ProductId = productId,
            MovementType = StockMovementType.Restock,
            QuantityChange = quantity,
            Note = string.IsNullOrWhiteSpace(note) ? "Restock" : note.Trim()
        }, ct);

        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> AdjustStockAsync(int productId, int quantityChange, string note, CancellationToken ct = default)
    {
        if (quantityChange == 0)
            return Result.Failure("The adjustment cannot be zero.");

        if (string.IsNullOrWhiteSpace(note))
            return Result.Failure("Please give a reason for the stock adjustment.");

        var product = await _unitOfWork.Repository<Product>().GetByIdAsync(productId, ct);
        if (product is null)
            return Result.Failure("Product not found.");

        if (product.StockQuantity + quantityChange < 0)
            return Result.Failure($"Stock cannot go below zero. Current stock is {product.StockQuantity}.");

        product.StockQuantity += quantityChange;
        product.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.Repository<StockMovement>().AddAsync(new StockMovement
        {
            ProductId = productId,
            MovementType = StockMovementType.Adjustment,
            QuantityChange = quantityChange,
            Note = note.Trim()
        }, ct);

        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<IReadOnlyList<LowStockDto>> GetLowStockAsync(CancellationToken ct = default)
    {
        var defaultThreshold = _settings.DefaultLowStockThreshold;

        var products = await _unitOfWork.Repository<Product>().FindAsync(p =>
            p.IsActive &&
            p.StockQuantity <= (p.LowStockThreshold > 0 ? p.LowStockThreshold : defaultThreshold), ct);

        return products
            .OrderBy(p => p.StockQuantity)
            .Select(p => new LowStockDto(
                p.Id,
                p.Name,
                p.SKU,
                p.StockQuantity,
                p.LowStockThreshold > 0 ? p.LowStockThreshold : defaultThreshold))
            .ToList();
    }

    public async Task<IReadOnlyList<StockMovementDto>> GetHistoryAsync(int productId, CancellationToken ct = default)
    {
        var movements = await _unitOfWork.Repository<StockMovement>().FindAsync(m => m.ProductId == productId, ct);

        return movements
            .OrderByDescending(m => m.CreatedAt)
            .Select(m => new StockMovementDto(m.Id, m.MovementType, m.QuantityChange, m.Note, m.OrderId, m.CreatedAt))
            .ToList();
    }
}