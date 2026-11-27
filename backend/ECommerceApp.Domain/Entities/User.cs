using ECommerceApp.Domain.Entities;
using ECommerceApp.Domain.Enums;

namespace ECommerceApp.Domain.Entities;

public class User : EntityBase
{
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public string PasswordHash { get; set; }
    public string FirstName { get; set; }
    public UserRole Role { get; set; }

    public List<Address> Addresses { get; set; }
    public List<Order> Orders { get; set; }
    public Wishlist Wishlist { get; set; }
    public ICollection<Cart> Carts { get; set; } = new List<Cart>();
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}