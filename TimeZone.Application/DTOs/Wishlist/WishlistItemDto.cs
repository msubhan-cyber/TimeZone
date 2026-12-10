using System;
using System.Collections.Generic;
using System.Text;

namespace TimeZone.Application.DTOs.Wishlist
{
    public record WishlistItemDto(int Id, int ProductId, string ProductName,
decimal Price, decimal? DiscountPrice, string? ImageUrl, bool InStock, DateTime AddedAt);
}
