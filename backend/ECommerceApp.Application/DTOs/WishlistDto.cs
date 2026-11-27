using ECommerceApp.Application.Dtos;
using ECommerceApp.Application.Dtos.Common;

namespace ECommerceApp.Application.Dtos
{
    public class WishlistDto : BaseDto
    {
        public Guid UserId { get; set; }
        public UserDto User { get; set; }
        public List<WishlistItemDto> Items { get; set; }
    }

    public class WishlistItemDto : BaseDto
    {
        public Guid ProductId { get; set; }
        public ProductDto Product { get; set; }
    }
}