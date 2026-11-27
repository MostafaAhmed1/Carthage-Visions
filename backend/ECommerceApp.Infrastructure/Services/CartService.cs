using ECommerceApp.Application.Dtos;
using ECommerceApp.Application.Interfaces;
using ECommerceApp.Domain.Entities;
using ECommerceApp.Domain.Interfaces;

namespace ECommerceApp.Infrastructure.Services;

public class CartService : ICartService
{
    private readonly IUnitOfWork _unitOfWork;

    public CartService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<CartDto> GetCartAsync(Guid userId)
    {
        var cart = await GetOrCreateCartEntityAsync(userId);
        return MapToDto(cart);
    }

    public async Task<CartDto> AddToCartAsync(Guid userId, AddToCartDto addToCartDto)
    {
        var cart = await GetOrCreateCartEntityAsync(userId);
        var product = await _unitOfWork.Products.GetProductWithDetailsAsync(addToCartDto.ProductId);
        
        if (product == null)
            throw new Exception("Product not found");

        if (!product.IsAvailable || product.StockQuantity < addToCartDto.Quantity)
            throw new Exception("Product is not available in requested quantity");

        var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == addToCartDto.ProductId);
        
        if (existingItem != null)
        {
            existingItem.Quantity += addToCartDto.Quantity;
        }
        else
        {
            var newItem = new CartItem
            {
                CartId = cart.Id,
                ProductId = product.Id,
                Quantity = addToCartDto.Quantity,
                BasePrice = product.BasePrice,
                DiscountedUnitPrice = product.DiscountedPrice,
                IsActive = product.IsAvailable
            };
            cart.Items.Add(newItem);
        }
                
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(cart);
    }

    public async Task<CartDto> UpdateCartItemAsync(Guid userId, UpdateCartItemDto updateCartDto)
    {
        var cart = await GetOrCreateCartEntityAsync(userId);
        var cartItem = cart.Items.FirstOrDefault(i => i.Id == updateCartDto.CartItemId);

        if (cartItem == null)
            throw new Exception("Cart item not found");

        var product = await _unitOfWork.Products.GetByIdAsync(cartItem.ProductId);
        if (product.StockQuantity < updateCartDto.Quantity)
            throw new Exception("Product is not available in requested quantity");

        cartItem.Quantity = updateCartDto.Quantity;

        await _unitOfWork.SaveChangesAsync();
        return MapToDto(cart);
    }

    public async Task<CartDto> RemoveFromCartAsync(Guid userId, Guid cartItemId)
    {
        var cart = await GetOrCreateCartEntityAsync(userId);
        var cartItem = cart.Items.FirstOrDefault(i => i.Id == cartItemId);

        if (cartItem == null)
            throw new Exception("Cart item not found");

        cart.Items.Remove(cartItem);

        await _unitOfWork.SaveChangesAsync();
        return MapToDto(cart);
    }

    public async Task ClearCartAsync(Guid userId)
    {
        var cart = await GetOrCreateCartEntityAsync(userId);
        cart.Items.Clear();

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<CartDto> MergeGuestCartAsync(Guid userId, MergeCartDto dto)
    {
        var cart = await GetOrCreateCartEntityAsync(userId);

        foreach (var guestItem in dto.Items.Where(i => i.Quantity > 0))
        {
            var product = await _unitOfWork.Products.GetProductWithDetailsAsync(guestItem.ProductId);
            if (product == null || !product.IsAvailable) continue;

            var existing = cart.Items.FirstOrDefault(i => i.ProductId == guestItem.ProductId);
            var combined = Math.Max(existing?.Quantity ?? 0, guestItem.Quantity);
            var quantity = Math.Min(combined, product.StockQuantity);
            if (quantity <= 0) continue;

            if (existing != null)
            {
                existing.Quantity = quantity;
                existing.BasePrice = product.BasePrice;
                existing.DiscountedUnitPrice = product.DiscountedPrice;
                existing.IsActive = product.IsAvailable;
            }
            else
            {
                cart.Items.Add(new CartItem
                {
                    CartId = cart.Id,
                    ProductId = product.Id,
                    Quantity = quantity,
                    BasePrice = product.BasePrice,
                    DiscountedUnitPrice = product.DiscountedPrice,
                    IsActive = product.IsAvailable,
                });
            }
        }

        await _unitOfWork.SaveChangesAsync();
        return MapToDto(cart);
    }

    public async Task<CartDto> GetOrCreateCartAsync(Guid userId)
    {
        var cart = await GetOrCreateCartEntityAsync(userId);
        return MapToDto(cart);
    }

    private async Task<Cart> GetOrCreateCartEntityAsync(Guid userId)
    {
        var cart = await _unitOfWork.Carts.GetActiveCartByUserIdAsync(userId);

        if (cart == null)
        {
            cart = new Cart
            {
                UserId = userId,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
            await _unitOfWork.Carts.AddAsync(cart);
            await _unitOfWork.SaveChangesAsync();
        }

        return cart;
    }

    private CartDto MapToDto(Cart cart)
    {
        return new CartDto
        {
            Id = cart.Id,
            UserId = cart.UserId,
            Items = cart.Items.Select(item => new CartItemDto
            {
                Id = item.Id,
                ProductId = item.ProductId,
                ProductName = item.Product?.Name,
                ProductImage = item.Product?.Images?.FirstOrDefault()?.Url,
                Quantity = item.Quantity,
                StockQuantity = item.Product?.StockQuantity ?? 0,
                UnitPrice = item.DiscountedUnitPrice.HasValue? item.DiscountedUnitPrice.Value : item.BasePrice,
                Subtotal = item.Subtotal
            }).ToList(),
            TotalAmount = cart.TotalAmount,
            IsActive = cart.IsActive,
            CreatedAt = cart.CreatedAt,
            UpdatedAt = cart.UpdatedAt
        };
    }
}