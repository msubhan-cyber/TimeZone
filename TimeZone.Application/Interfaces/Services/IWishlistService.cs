using System;
using System.Collections.Generic;
using System.Text;
using TimeZone.Application.Common;
using TimeZone.Application.DTOs.Wishlist;

namespace TimeZone.Application.Interfaces.Services
{
    public interface IWishlistService
    {
        Task<IReadOnlyList<WishlistItemDto>> GetAsync(string userId);
        Task<Result> AddAsync(string userId, int productId);
        Task<Result> RemoveAsync(string userId, int productId);
        Task<bool> ContainsAsync(string userId, int productId);
    }
}
