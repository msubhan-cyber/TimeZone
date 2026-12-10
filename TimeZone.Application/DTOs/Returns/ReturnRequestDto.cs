using TimeZone.Domain.Enums;

namespace TimeZone.Application.DTOs.Returns;

public record ReturnItemDto(int OrderItemId, string ProductName, int Quantity, decimal UnitPrice);

public record ReturnRequestDto(
    int Id,
    string ReturnNumber,
    int OrderId,
    string OrderNumber,
    string CustomerName,
    string Reason,
    ReturnStatus Status,
    decimal? RefundAmount,
    RefundStatus RefundStatus,
    string? AdminRemarks,
    DateTime RequestedAt,
    DateTime? ProcessedAt,
    IReadOnlyList<ReturnItemDto> Items);