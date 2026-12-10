namespace TimeZone.Application.DTOs.Carts;

public record CartItemDto(
    int Id,
    int ProductId,
    string ProductName,
    string? ImageUrl,
    decimal Price,
    decimal UnitPrice,
    int Quantity,
    int StockAvailable,
    decimal LineTotal)
{
    public bool ExceedsStock => Quantity > StockAvailable;
}