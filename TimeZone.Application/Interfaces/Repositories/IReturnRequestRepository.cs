using TimeZone.Application.Common;
using TimeZone.Domain.Entities.AfterSales;
using TimeZone.Domain.Enums;

namespace TimeZone.Application.Interfaces.Repositories;

public interface IReturnRequestRepository : IGenericRepository<ReturnRequest>
{
    Task<ReturnRequest?> GetByIdWithDetailsAsync(int returnRequestId, CancellationToken ct = default);
    Task<IReadOnlyList<ReturnRequest>> GetByUserIdAsync(string userId, CancellationToken ct = default);
    Task<PagedResult<ReturnRequest>> GetPagedAsync(ReturnStatus? status, int pageNumber, int pageSize, CancellationToken ct = default);
    Task<string> GenerateReturnNumberAsync(CancellationToken ct = default);
}