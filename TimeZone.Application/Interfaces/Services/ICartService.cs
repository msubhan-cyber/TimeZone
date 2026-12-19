using TimeZone.Application.Common;
using TimeZone.Application.DTOs.Carts;

namespace TimeZone.Application.Interfaces.Services;

public interface ICartService
{
    Task<CartDto> GetCartAsync(string userId, CancellationToken ct = default);
    Task<int> GetItemCountAsync(string userId, CancellationToken ct = default);
    Task<Result> AddItemAsync(string userId, int productId, int quantity, CancellationToken ct = default);
    Task<Result> UpdateQuantityAsync(string userId, int cartItemId, int quantity, CancellationToken ct = default);
    Task<Result> RemoveItemAsync(string userId, int cartItemId, CancellationToken ct = default);
    Task ClearAsync(string userId, CancellationToken ct = default);

    Task<CartDto> GetGuestCartAsync(IReadOnlyList<GuestCartLine> lines, CancellationToken ct = default);
    Task<Result> CheckGuestQuantityAsync(int productId, int quantity, CancellationToken ct = default);
    Task MergeGuestCartAsync(string userId, IReadOnlyList<GuestCartLine> lines, CancellationToken ct = default);
}