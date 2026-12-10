namespace TimeZone.Application.DTOs.Carts;

public record CartDto(
    int CartId,
    IReadOnlyList<CartItemDto> Items,
    decimal SubTotal,
    decimal DiscountAmount,
    decimal DeliveryCharge,
    decimal Total)
{
    public int TotalQuantity => Items.Sum(i => i.Quantity);
    public bool IsEmpty => Items.Count == 0;
    public bool HasStockIssues => Items.Any(i => i.ExceedsStock);

    public static CartDto Empty => new(0, Array.Empty<CartItemDto>(), 0, 0, 0, 0);
}