using ECommerceApp.Domain.Enums;

namespace ECommerceApp.Domain.Entities;

public class Order : EntityBase
{
    public Guid UserId { get; set; }
    public User User { get; set; }
    public List<OrderItem> Items { get; set; }
    public OrderStatus Status { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal? DiscountAmount { get; set; }
    public string? OrderNumber { get; set; }
    public Guid? ShippingAddressId { get; set; }
    public Address? ShippingAddress { get; set; }
    /// <summary>
    /// Method chosen by the customer at checkout. Null only for legacy rows
    /// created before this field existed; those fall back to payment details.
    /// </summary>
    public PaymentMethod? PaymentMethod { get; set; }
    public Payment? PaymentDetails { get; set; }
    public Guid? DiscountId { get; set; }
    public Discount? Discount { get; set; }
}
