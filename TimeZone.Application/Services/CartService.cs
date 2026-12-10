using TimeZone.Application.Common;
using TimeZone.Application.DTOs.Carts;
using TimeZone.Application.Interfaces.Repositories;
using TimeZone.Application.Interfaces.Services;

namespace TimeZone.Application.Services;

public class CartService : ICartService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly StoreSettings _settings;

    public CartService(IUnitOfWork unitOfWork, StoreSettings settings)
    {
        _unitOfWork = unitOfWork;
        _settings = settings;
    }

    public Task<CartDto> GetCartAsync(string userId, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<int> GetItemCountAsync(string userId, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<Result> AddItemAsync(string userId, int productId, int quantity, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<Result> UpdateQuantityAsync(string userId, int cartItemId, int quantity, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<Result> RemoveItemAsync(string userId, int cartItemId, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task ClearAsync(string userId, CancellationToken ct = default)
        => throw new NotImplementedException();
}