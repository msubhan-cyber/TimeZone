using TimeZone.Domain.Enums;

namespace TimeZone.Application.DTOs.Orders;

public record OrderItemDto(
    int Id,
    int ProductId,
    string ProductName,
    string? ImageUrl,
    decimal UnitPrice,
    int Quantity,
    decimal LineTotal,
    bool CanReview,
    bool HasWarranty,
    int ReturnableQuantity);

public record PaymentDto(
    int Id,
    PaymentMethod Method,
    decimal Amount,
    PaymentStatus Status,
    string? TransactionRef,
    DateTime CreatedAt,
    DateTime? PaidAt);

public record OrderDetailsDto(
    int Id,
    string OrderNumber,
    DateTime OrderDate,
    OrderStatus Status,
    PaymentMethod PaymentMethod,
    PaymentStatus? LatestPaymentStatus,
    decimal SubTotal,
    decimal DiscountAmount,
    decimal DeliveryCharge,
    decimal TotalAmount,
    string ShipName,
    string ShipPhone,
    string ShipAddress,
    string ShipCity,
    string? ShipPostalCode,
    string CustomerName,
    string? CustomerEmail,
    IReadOnlyList<OrderItemDto> Items,
    IReadOnlyList<PaymentDto> Payments,
    IReadOnlyList<OrderStatusStepDto> History,
    ShipmentDto? Shipment,
    bool CanCancel,
    bool CanReturn,
    bool CanRetryPayment);