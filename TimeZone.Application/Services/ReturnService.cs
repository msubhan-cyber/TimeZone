using TimeZone.Application.Common;
using TimeZone.Application.DTOs.Returns;
using TimeZone.Application.Interfaces.Repositories;
using TimeZone.Application.Interfaces.Services;
using TimeZone.Domain.Enums;

namespace TimeZone.Application.Services;

public class ReturnService : IReturnService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly StoreSettings _settings;

    public ReturnService(IUnitOfWork unitOfWork, StoreSettings settings)
    {
        _unitOfWork = unitOfWork;
        _settings = settings;
    }

    public Task<Result<string>> CreateAsync(string userId, CreateReturnDto dto, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<IReadOnlyList<ReturnRequestDto>> GetMyReturnsAsync(string userId, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<ReturnRequestDto?> GetMyReturnAsync(string userId, int returnRequestId, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<PagedResult<ReturnRequestDto>> GetReturnsAsync(ReturnStatus? status, int pageNumber, int pageSize, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<ReturnRequestDto?> GetReturnAsync(int returnRequestId, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<Result> ApproveAsync(int returnRequestId, string? remarks, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<Result> RejectAsync(int returnRequestId, string remarks, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<Result> MarkReceivedAsync(int returnRequestId, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<Result> RefundAsync(int returnRequestId, decimal? amount, string? remarks, CancellationToken ct = default)
        => throw new NotImplementedException();
}