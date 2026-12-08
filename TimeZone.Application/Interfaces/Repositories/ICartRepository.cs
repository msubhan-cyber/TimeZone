using TimeZone.Domain.Entities.Shopping;

namespace TimeZone.Application.Interfaces.Repositories;

public interface ICartRepository : IGenericRepository<Cart>
{
    Task<Cart?> GetByUserIdAsync(string userId, CancellationToken ct = default);
    Task<Cart?> GetByUserIdWithItemsAsync(string userId, CancellationToken ct = default);
    Task<int> GetItemCountAsync(string userId, CancellationToken ct = default);
}