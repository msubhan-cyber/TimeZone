using TimeZone.Application.Interfaces.Repositories;
using TimeZone.Domain.Entities.Shopping;
using TimeZone.Infrastructure.Data;

namespace TimeZone.Infrastructure.Repositories;

public class CartRepository : GenericRepository<Cart>, ICartRepository
{
    public CartRepository(ApplicationDbContext context) : base(context)
    {
    }

    public Task<Cart?> GetByUserIdAsync(string userId, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<Cart?> GetByUserIdWithItemsAsync(string userId, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<int> GetItemCountAsync(string userId, CancellationToken ct = default)
        => throw new NotImplementedException();
}