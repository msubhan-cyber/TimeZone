
using TimeZone.Application.Common;
using TimeZone.Application.DTOs.Wishlist;
using TimeZone.Application.Interfaces.Repositories;
using TimeZone.Application.Interfaces.Services;
using TimeZone.Domain.Entities.Shopping;

namespace TimeZone.Application.Services;

public class WishlistService : IWishlistService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IProductService _productService;

    public WishlistService(
        IUnitOfWork unitOfWork,
        IProductService productService)
    {
        _unitOfWork = unitOfWork;
        _productService = productService;
    }

    public async Task<IReadOnlyList<WishlistItemDto>> GetAsync(string userId)
    {
        var items = await _unitOfWork.Repository<WishlistItem>()
            .FindAsync(x => x.UserId == userId);

        var result = new List<WishlistItemDto>();

        foreach (var item in items.OrderByDescending(x => x.AddedAt))
        {
            var product = await _productService.GetDetailsAsync(item.ProductId);

            if (product == null)
                continue;

            result.Add(new WishlistItemDto(
                item.Id,
                product.Id,
                product.Name,
                product.Price,
                product.DiscountPrice,
                product.ImageUrls.FirstOrDefault(),
                product.StockQuantity > 0,
                item.AddedAt
            ));
        }

        return result;
    }

    public async Task<Result> AddAsync(string userId, int productId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            return Result.Failure("Please log in to add items to your wishlist.");

        if (productId <= 0)
            return Result.Failure("Invalid product.");

        var product = await _productService.GetDetailsAsync(productId);

        if (product == null)
            return Result.Failure("Product not found.");

        var repository = _unitOfWork.Repository<WishlistItem>();

        var alreadyExists = await repository.AnyAsync(
            x => x.UserId == userId && x.ProductId == productId);

        if (alreadyExists)
            return Result.Failure("This product is already in your wishlist.");

        await repository.AddAsync(new WishlistItem
        {
            UserId = userId,
            ProductId = productId,
            AddedAt = DateTime.UtcNow
        });

        await _unitOfWork.SaveChangesAsync();

        return Result.Success();
    }

    public async Task<Result> RemoveAsync(string userId, int productId)
    {
        var repository = _unitOfWork.Repository<WishlistItem>();

        var item = await repository.FirstOrDefaultAsync(
            x => x.UserId == userId && x.ProductId == productId);

        if (item == null)
            return Result.Failure("Wishlist item not found.");

        repository.Remove(item);

        await _unitOfWork.SaveChangesAsync();

        return Result.Success();
    }

    public async Task<bool> ContainsAsync(string userId, int productId)
    {
        return await _unitOfWork.Repository<WishlistItem>()
            .AnyAsync(x => x.UserId == userId && x.ProductId == productId);
    }
}
