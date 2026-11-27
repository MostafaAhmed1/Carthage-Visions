namespace ECommerceApp.Domain.Entities;

public class Wishlist : EntityBase
{
    public Guid UserId { get; set; }
    public User User { get; set; }
    public List<WishlistItem> Items { get; set; }
}

public class WishlistItem : EntityBase
{
    public Guid WishlistId { get; set; }
    public Wishlist Wishlist { get; set; }
    public Guid ProductId { get; set; }
    public Product Product { get; set; }
    public bool IsActive { get; set; } = true; // Indicates if the item is still in the wishlist
}