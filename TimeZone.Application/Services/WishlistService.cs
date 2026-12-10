using TimeZone.Application.Common;
using TimeZone.Application.DTOs.Wishlist;
using TimeZone.Application.Interfaces.Services;

namespace TimeZone.Application.Services;

public class WishlistService : IWishlistService
{
    public Task<IReadOnlyList<WishlistItemDto>> GetAsync(string userId)
        => throw new NotImplementedException();

    public Task<Result> AddAsync(string userId, int productId)
        => throw new NotImplementedException();

    public Task<Result> RemoveAsync(string userId, int productId)
        => throw new NotImplementedException();

    public Task<bool> ContainsAsync(string userId, int productId)
        => throw new NotImplementedException();
}