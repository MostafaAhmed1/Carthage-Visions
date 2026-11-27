using System;

namespace ECommerceApp.Domain.Entities;

public class CartItem : EntityBase
{
    public Guid CartId { get; set; }
    public Cart Cart { get; set; }
    public Guid ProductId { get; set; }
    public Product Product { get; set; }
    public int Quantity { get; set; }
    public decimal BasePrice { get; set; }
    public decimal? DiscountedUnitPrice { get; set; }
    public decimal Subtotal => (DiscountedUnitPrice ?? BasePrice) * Quantity;
    public bool IsActive { get; set; } = true;
}