using TimeZone.Domain.Enums;

namespace TimeZone.Application.DTOs.Orders;

public record OrderSummaryDto(
    int Id,
    string OrderNumber,
    DateTime OrderDate,
    OrderStatus Status,
    PaymentMethod PaymentMethod,
    int ItemCount,
    decimal TotalAmount,
    string CustomerName);