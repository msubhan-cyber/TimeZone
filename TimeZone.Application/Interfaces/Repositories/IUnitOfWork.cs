namespace TimeZone.Application.Interfaces.Repositories;

public interface IUnitOfWork : IDisposable
{
    IGenericRepository<T> Repository<T>() where T : class;

    IProductRepository Products { get; }
    ICartRepository Carts { get; }
    IOrderRepository Orders { get; }
    IReviewRepository Reviews { get; }
    IReturnRequestRepository ReturnRequests { get; }

    Task<int> SaveChangesAsync(CancellationToken ct = default);
}