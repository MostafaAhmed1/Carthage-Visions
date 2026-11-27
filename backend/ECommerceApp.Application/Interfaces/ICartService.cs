using System;
using System.Threading.Tasks;
using ECommerceApp.Application.Dtos;

namespace ECommerceApp.Application.Interfaces;

public interface ICartService
{
    Task<CartDto> GetCartAsync(Guid userId);
    Task<CartDto> AddToCartAsync(Guid userId, AddToCartDto addToCartDto);
    Task<CartDto> UpdateCartItemAsync(Guid userId, UpdateCartItemDto updateCartDto);
    Task<CartDto> RemoveFromCartAsync(Guid userId, Guid cartItemId);
    Task ClearCartAsync(Guid userId);
    Task<CartDto> MergeGuestCartAsync(Guid userId, MergeCartDto dto);
    Task<CartDto> GetOrCreateCartAsync(Guid userId);
}