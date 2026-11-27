using ECommerceApp.Application.Dtos;
using ECommerceApp.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ECommerceApp.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    [HttpGet]
    public async Task<ActionResult<CartDto>> GetCart()
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
        var cart = await _cartService.GetCartAsync(userId);
        return Ok(cart);
    }

    [HttpPost("items")]
    public async Task<ActionResult<CartDto>> AddToCart([FromBody] AddToCartDto addToCartDto)
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
        var cart = await _cartService.AddToCartAsync(userId, addToCartDto);
        return Ok(cart);
    }

    [HttpPut("items/{cartItemId}")]
    public async Task<ActionResult<CartDto>> UpdateCartItem(Guid cartItemId, [FromBody] UpdateCartItemDto updateCartItemDto)
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
        var cart = await _cartService.UpdateCartItemAsync(userId, updateCartItemDto);
        return Ok(cart);
    }

    [HttpDelete("items/{cartItemId}")]
    public async Task<ActionResult<CartDto>> RemoveCartItem(Guid cartItemId)
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
        var cart = await _cartService.RemoveFromCartAsync(userId, cartItemId);
        return Ok(cart);
    }

    [HttpDelete]
    public async Task<ActionResult> ClearCart()
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
        await _cartService.ClearCartAsync(userId);
        return NoContent();
    }

    [HttpPost("merge")]
    public async Task<ActionResult<CartDto>> MergeGuestCart([FromBody] MergeCartDto dto)
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
        var cart = await _cartService.MergeGuestCartAsync(userId, dto);
        return Ok(cart);
    }

    [HttpGet("history")]
    public async Task<ActionResult<List<CartDto>>> GetCartHistory()
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
        var cartHistory = await _cartService.GetCartAsync(userId);
        return Ok(cartHistory);
    }

    [HttpGet("products/{productId}")]
    public async Task<ActionResult<bool>> IsProductInCart(Guid productId)
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
        var cart = await _cartService.GetCartAsync(userId);
        var isInCart = cart.Items.Any(item => item.ProductId == productId);
        return Ok(isInCart);
    }
}