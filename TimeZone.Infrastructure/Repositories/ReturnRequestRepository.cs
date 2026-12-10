using TimeZone.Application.Common;
using TimeZone.Application.Interfaces.Repositories;
using TimeZone.Domain.Entities.AfterSales;
using TimeZone.Domain.Enums;
using TimeZone.Infrastructure.Data;

namespace TimeZone.Infrastructure.Repositories;

public class ReturnRequestRepository : GenericRepository<ReturnRequest>, IReturnRequestRepository
{
    public ReturnRequestRepository(ApplicationDbContext context) : base(context)
    {
    }

    public Task<ReturnRequest?> GetByIdWithDetailsAsync(int returnRequestId, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<IReadOnlyList<ReturnRequest>> GetByUserIdAsync(string userId, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<PagedResult<ReturnRequest>> GetPagedAsync(ReturnStatus? status, int pageNumber, int pageSize, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<string> GenerateReturnNumberAsync(CancellationToken ct = default)
        => throw new NotImplementedException();
}