using TimeZone.Application.Interfaces.Repositories;
using TimeZone.Infrastructure.Data;

namespace TimeZone.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private readonly Dictionary<Type, object> _repositories = new();

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
        Products = new ProductRepository(context);
        Carts = new CartRepository(context);
        Orders = new OrderRepository(context);
        Reviews = new ReviewRepository(context);
        ReturnRequests = new ReturnRequestRepository(context);
    }

    public IProductRepository Products { get; }
    public ICartRepository Carts { get; }
    public IOrderRepository Orders { get; }
    public IReviewRepository Reviews { get; }
    public IReturnRequestRepository ReturnRequests { get; }

    public IGenericRepository<T> Repository<T>() where T : class
    {
        if (!_repositories.TryGetValue(typeof(T), out var repository))
        {
            repository = new GenericRepository<T>(_context);
            _repositories[typeof(T)] = repository;
        }
        return (IGenericRepository<T>)repository;
    }

    public Task<int> SaveChangesAsync(CancellationToken ct = default)
        => _context.SaveChangesAsync(ct);

    public void Dispose() => GC.SuppressFinalize(this);
}