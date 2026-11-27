using ECommerceApp.Application.Common;
using ECommerceApp.Application.Dtos;
using ECommerceApp.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WishlistsController : ControllerBase
    {
        private readonly IWishlistService _wishlistService;

        public WishlistsController(IWishlistService wishlistService)
        {
            _wishlistService = wishlistService;
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<Result<WishlistDto>>> GetUserWishlist(Guid userId)
        {
            try
            {
                var wishlist = await _wishlistService.GetUserWishlistAsync(userId);
                // A customer with no saved items has an empty wishlist, not a
                // missing resource. Returning 404 makes the storefront emit a
                // console error on every authenticated product view.
                wishlist ??= new WishlistDto
                {
                    UserId = userId,
                    Items = new List<WishlistItemDto>()
                };
                return Ok(Result<WishlistDto>.SuccessResult(wishlist));
            }
            catch (Exception ex)
            {
                return BadRequest(Result<WishlistDto>.FailureResult($"Error retrieving wishlist: {ex.Message}"));
            }
        }

        [HttpPost("user/{userId}/products/{productId}")]
        public async Task<ActionResult<Result<bool>>> AddProductToWishlist(Guid userId, Guid productId)
        {
            try
            {
                var result = await _wishlistService.AddProductToWishlistAsync(userId, productId);
                if (!result) 
                    return BadRequest(Result<bool>.FailureResult("Failed to add product to wishlist"));
                return Ok(Result<bool>.SuccessResult(true));
            }
            catch (Exception ex)
            {
                return BadRequest(Result<bool>.FailureResult($"Error adding product to wishlist: {ex.Message}"));
            }
        }

        [HttpDelete("user/{userId}/products/{productId}")]
        public async Task<ActionResult<Result<bool>>> RemoveProductFromWishlist(Guid userId, Guid productId)
        {
            try
            {
                var result = await _wishlistService.RemoveProductFromWishlistAsync(userId, productId);
                if (!result) 
                    return NotFound(Result<bool>.FailureResult("Product not found in wishlist"));
                return Ok(Result<bool>.SuccessResult(true));
            }
            catch (Exception ex)
            {
                return BadRequest(Result<bool>.FailureResult($"Error removing product from wishlist: {ex.Message}"));
            }
        }

        [HttpDelete("user/{userId}")]
        public async Task<ActionResult<Result<bool>>> ClearWishlist(Guid userId)
        {
            try
            {
                var result = await _wishlistService.ClearWishlistAsync(userId);
                if (!result) 
                    return NotFound(Result<bool>.FailureResult("Wishlist not found"));
                return Ok(Result<bool>.SuccessResult(true));
            }
            catch (Exception ex)
            {
                return BadRequest(Result<bool>.FailureResult($"Error clearing wishlist: {ex.Message}"));
            }
        }

        [HttpGet("user/{userId}/products/{productId}")]
        public async Task<ActionResult<Result<bool>>> IsProductInWishlist(Guid userId, Guid productId)
        {
            try
            {
                var result = await _wishlistService.IsProductInWishlistAsync(userId, productId);
                return Ok(Result<bool>.SuccessResult(result));
            }
            catch (Exception ex)
            {
                return BadRequest(Result<bool>.FailureResult($"Error checking wishlist: {ex.Message}"));
            }
        }
    }
}