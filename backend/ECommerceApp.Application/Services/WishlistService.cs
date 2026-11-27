using ECommerceApp.Application.Common;
using ECommerceApp.Application.Dtos;
using ECommerceApp.Application.Interfaces;
using ECommerceApp.Domain.Entities;
using ECommerceApp.Domain.Interfaces;

namespace ECommerceApp.Application.Services
{
    public class WishlistService : IWishlistService
    {
        private readonly IUnitOfWork _unitOfWork;

        public WishlistService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<WishlistDto> GetUserWishlistAsync(Guid userId)
        {
            var wishlist = await _unitOfWork.Wishlists.GetUserWishlistAsync(userId);
            return MapToDto(wishlist);
        }

        public async Task<bool> AddProductToWishlistAsync(Guid userId, Guid productId)
        {
            var wishlist = await _unitOfWork.Wishlists.GetUserWishlistAsync(userId);
            
            if (wishlist == null)
            {
                wishlist = new Wishlist { UserId = userId };
                await _unitOfWork.Wishlists.AddAsync(wishlist);
            }

            if (wishlist.Items == null)            
                wishlist.Items = new List<WishlistItem>();

            if (wishlist.Items.Any(i => i.ProductId == productId))
                return false;

            wishlist.Items.Add(new WishlistItem { ProductId = productId });
            
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> RemoveProductFromWishlistAsync(Guid userId, Guid productId)
        {
            return await _unitOfWork.Wishlists.RemoveProductFromWishlistAsync(userId, productId);
        }

        public async Task<bool> ClearWishlistAsync(Guid userId)
        {
            var wishlist = await _unitOfWork.Wishlists.GetUserWishlistAsync(userId);
            if (wishlist == null) return false;

            wishlist.Items.Clear();
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> IsProductInWishlistAsync(Guid userId, Guid productId)
        {
            return await _unitOfWork.Wishlists.IsProductInWishlistAsync(userId, productId);
        }

        private static WishlistDto MapToDto(Wishlist wishlist)
        {
            if (wishlist == null) return null;

            return new WishlistDto
            {
                Id = wishlist.Id,
                UserId = wishlist.UserId,                
                User = wishlist.User != null ? new UserDto
                {
                    Id = wishlist.User.Id,
                    FirstName = wishlist.User.FirstName,
                    Email = wishlist.User.Email
                } : null,
                Items = wishlist.Items.Select(item => new WishlistItemDto
                {
                    Id = item.Id,
                    ProductId = item.ProductId,
                    Product = item.Product != null ? new ProductDto
                    {
                        Id = item.Product.Id,
                        Name = item.Product.Name,
                        NameAr = item.Product.NameAr ?? item.Product.Name,
                        NameEn = item.Product.NameEn ?? item.Product.Name,
                        Description = item.Product.Description,
                        DescriptionAr = item.Product.DescriptionAr ?? item.Product.Description,
                        DescriptionEn = item.Product.DescriptionEn ?? item.Product.Description,
                        Slug = SlugHelper.Resolve(item.Product.NameEn, item.Product.Name, item.Product.Id, "product"),
                        CategorySlug = item.Product.Category != null
                            ? SlugHelper.Resolve(item.Product.Category.NameEn, item.Product.Category.Name, item.Product.Category.Id, "category")
                            : string.Empty,
                        DiscountedPrice = item.Product.DiscountedPrice,
                        BasePrice = item.Product.BasePrice,
                        StockQuantity = item.Product.StockQuantity,
                        IsAvailable = item.Product.IsAvailable,
                        CategoryId = item.Product.CategoryId.Value,
                        CategoryName = item.Product.Category?.Name,
                        CategoryNameAr = item.Product.Category?.NameAr ?? item.Product.Category?.Name,
                        CategoryNameEn = item.Product.Category?.NameEn ?? item.Product.Category?.Name,
                        ImageUrls = item.Product.Images?.Select(img => img.Url).ToList(),
                        Images = item.Product.Images?.Select(img => new ImageDto
                        {
                            Id = img.Id,
                            FileName = img.FileName,
                            FilePath = img.Url,
                        }).ToList(),
                    } : null
                }).ToList(),
                CreatedAt = wishlist.CreatedAt,
                UpdatedAt = wishlist.UpdatedAt
            };
        }

    }
}