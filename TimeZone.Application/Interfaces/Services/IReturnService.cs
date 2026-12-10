using TimeZone.Application.Common;
using TimeZone.Application.DTOs.Returns;
using TimeZone.Domain.Enums;

namespace TimeZone.Application.Interfaces.Services;

public interface IReturnService
{
    Task<Result<string>> CreateAsync(string userId, CreateReturnDto dto, CancellationToken ct = default);
    Task<IReadOnlyList<ReturnRequestDto>> GetMyReturnsAsync(string userId, CancellationToken ct = default);
    Task<ReturnRequestDto?> GetMyReturnAsync(string userId, int returnRequestId, CancellationToken ct = default);

    Task<PagedResult<ReturnRequestDto>> GetReturnsAsync(ReturnStatus? status, int pageNumber, int pageSize, CancellationToken ct = default);
    Task<ReturnRequestDto?> GetReturnAsync(int returnRequestId, CancellationToken ct = default);
    Task<Result> ApproveAsync(int returnRequestId, string? remarks, CancellationToken ct = default);
    Task<Result> RejectAsync(int returnRequestId, string remarks, CancellationToken ct = default);
    Task<Result> MarkReceivedAsync(int returnRequestId, CancellationToken ct = default);
    Task<Result> RefundAsync(int returnRequestId, decimal? amount, string? remarks, CancellationToken ct = default);
}