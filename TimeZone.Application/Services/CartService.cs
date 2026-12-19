using TimeZone.Application.Common;
using TimeZone.Application.DTOs.Carts;
using TimeZone.Application.Interfaces.Repositories;
using TimeZone.Application.Interfaces.Services;
using TimeZone.Domain.Entities.Catalog;
using TimeZone.Domain.Entities.Shopping;

namespace TimeZone.Application.Services;

public class CartService : ICartService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly StoreSettings _settings;

    public CartService(IUnitOfWork unitOfWork, StoreSettings settings)
    {
        _unitOfWork = unitOfWork;
        _settings = settings;
    }

    public async Task<CartDto> GetCartAsync(string userId, CancellationToken ct = default)
    {
        var cart = await _unitOfWork.Carts.GetByUserIdWithItemsAsync(userId, ct);
        if (cart is null || cart.Items.Count == 0)
            return CartDto.Empty;

        var items = cart.Items.OrderBy(i => i.AddedAt).Select(MapItem).ToList();
        var subTotal = items.Sum(i => i.Price * i.Quantity);
        var total = items.Sum(i => i.LineTotal);
        var delivery = _settings.DeliveryCharge;

        return new CartDto(cart.Id, items, subTotal, subTotal - total, delivery, total + delivery);
    }

    public Task<int> GetItemCountAsync(string userId, CancellationToken ct = default)
        => _unitOfWork.Carts.GetItemCountAsync(userId, ct);

    public async Task<Result> AddItemAsync(string userId, int productId, int quantity, CancellationToken ct = default)
    {
        if (quantity < 1)
            return Result.Failure("Quantity must be at least 1.");

        var product = await _unitOfWork.Repository<Product>().GetByIdAsync(productId, ct);
        if (product is null || !product.IsActive)
            return Result.Failure("This product is not available.");

        var cart = await _unitOfWork.Carts.GetByUserIdWithItemsAsync(userId, ct);
        if (cart is null)
        {
            cart = new Cart { UserId = userId };
            await _unitOfWork.Carts.AddAsync(cart, ct);
        }

        var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);
        var newQuantity = (item?.Quantity ?? 0) + quantity;

        if (newQuantity > product.StockQuantity)
            return Result.Failure(product.StockQuantity == 0
                ? $"{product.Name} is out of stock."
                : $"Only {product.StockQuantity} of {product.Name} left in stock.");

        if (item is null)
            cart.Items.Add(new CartItem { ProductId = productId, Quantity = quantity });
        else
            item.Quantity = newQuantity;

        cart.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> UpdateQuantityAsync(string userId, int cartItemId, int quantity, CancellationToken ct = default)
    {
        var cart = await _unitOfWork.Carts.GetByUserIdWithItemsAsync(userId, ct);
        var item = cart?.Items.FirstOrDefault(i => i.Id == cartItemId);
        if (cart is null || item is null)
            return Result.Failure("This item is not in your cart.");

        if (quantity < 1)
        {
            _unitOfWork.Repository<CartItem>().Remove(item);
        }
        else
        {
            if (quantity > item.Product.StockQuantity)
                return Result.Failure($"Only {item.Product.StockQuantity} of {item.Product.Name} left in stock.");

            item.Quantity = quantity;
        }

        cart.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> RemoveItemAsync(string userId, int cartItemId, CancellationToken ct = default)
    {
        var cart = await _unitOfWork.Carts.GetByUserIdWithItemsAsync(userId, ct);
        var item = cart?.Items.FirstOrDefault(i => i.Id == cartItemId);
        if (cart is null || item is null)
            return Result.Failure("This item is not in your cart.");

        _unitOfWork.Repository<CartItem>().Remove(item);
        cart.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task ClearAsync(string userId, CancellationToken ct = default)
    {
        var cart = await _unitOfWork.Carts.GetByUserIdWithItemsAsync(userId, ct);
        if (cart is null || cart.Items.Count == 0)
            return;

        foreach (var item in cart.Items.ToList())
            _unitOfWork.Repository<CartItem>().Remove(item);

        cart.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync(ct);
    }

    public async Task<CartDto> GetGuestCartAsync(IReadOnlyList<GuestCartLine> lines, CancellationToken ct = default)
    {
        if (lines.Count == 0)
            return CartDto.Empty;

        var items = new List<CartItemDto>();

        foreach (var line in lines)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(line.ProductId);
            if (product is null || !product.IsActive || line.Quantity < 1)
                continue;

            var unitPrice = product.DiscountPrice ?? product.Price;

            items.Add(new CartItemDto(
                product.Id,
                product.Id,
                product.Name,
                PrimaryImage(product),
                product.Price,
                unitPrice,
                line.Quantity,
                product.StockQuantity,
                unitPrice * line.Quantity));
        }

        if (items.Count == 0)
            return CartDto.Empty;

        var subTotal = items.Sum(i => i.Price * i.Quantity);
        var total = items.Sum(i => i.LineTotal);
        var delivery = _settings.DeliveryCharge;

        return new CartDto(0, items, subTotal, subTotal - total, delivery, total + delivery);
    }

    public async Task<Result> CheckGuestQuantityAsync(int productId, int quantity, CancellationToken ct = default)
    {
        if (quantity < 1)
            return Result.Failure("Quantity must be at least 1.");

        var product = await _unitOfWork.Products.GetByIdAsync(productId);
        if (product is null || !product.IsActive)
            return Result.Failure("This product is not available.");

        if (quantity > product.StockQuantity)
            return Result.Failure(product.StockQuantity == 0
                ? $"{product.Name} is out of stock."
                : $"Only {product.StockQuantity} of {product.Name} left in stock.");

        return Result.Success();
    }

    public async Task MergeGuestCartAsync(string userId, IReadOnlyList<GuestCartLine> lines, CancellationToken ct = default)
    {
        if (lines.Count == 0)
            return;

        var cart = await _unitOfWork.Carts.GetByUserIdWithItemsAsync(userId, ct);
        if (cart is null)
        {
            cart = new Cart { UserId = userId };
            await _unitOfWork.Carts.AddAsync(cart, ct);
        }

        foreach (var line in lines)
        {
            var product = await _unitOfWork.Repository<Product>().GetByIdAsync(line.ProductId, ct);
            if (product is null || !product.IsActive || product.StockQuantity < 1 || line.Quantity < 1)
                continue;

            var item = cart.Items.FirstOrDefault(i => i.ProductId == line.ProductId);
            var quantity = Math.Min((item?.Quantity ?? 0) + line.Quantity, product.StockQuantity);

            if (item is null)
                cart.Items.Add(new CartItem { ProductId = line.ProductId, Quantity = quantity });
            else
                item.Quantity = quantity;
        }

        cart.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync(ct);
    }

    private static CartItemDto MapItem(CartItem item)
    {
        var product = item.Product;
        var unitPrice = product.DiscountPrice ?? product.Price;

        return new CartItemDto(
            item.Id,
            product.Id,
            product.Name,
            PrimaryImage(product),
            product.Price,
            unitPrice,
            item.Quantity,
            product.StockQuantity,
            unitPrice * item.Quantity);
    }

    private static string? PrimaryImage(Product product)
        => product.Images
            .OrderByDescending(i => i.IsPrimary)
            .ThenBy(i => i.SortOrder)
            .Select(i => i.ImageUrl)
            .FirstOrDefault();
}