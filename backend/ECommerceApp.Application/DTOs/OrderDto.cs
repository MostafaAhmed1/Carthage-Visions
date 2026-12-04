using ECommerceApp.Application.Dtos;
using ECommerceApp.Application.Dtos.Common;
using ECommerceApp.Domain.Enums;

namespace ECommerceApp.Application.Dtos
{
    public class OrderDto : BaseDto
    {
        public string OrderNumber { get; set; }
        public Guid UserId { get; set; }
        public UserDto User { get; set; }
        public decimal TotalAmount { get; set; }
        public OrderStatus Status { get; set; }
        public AddressDto ShippingAddress { get; set; }
        public List<OrderItemDto> OrderItems { get; set; }
        
        // إضافة معلومات الدفع
        public PaymentDto? Payment { get; set; }
        public PaymentStatus PaymentStatus { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public bool IsPaymentRequired => PaymentMethod != PaymentMethod.CashOnDelivery;
        public bool IsPaymentPending =>
            IsPaymentRequired &&
            (Status == OrderStatus.Pending || Status == OrderStatus.PaymentFailed) &&
            (Payment == null || Payment.Status == PaymentStatus.Pending || Payment.Status == PaymentStatus.Failed);
    }

    public class CreateOrderDto
    {
        public Guid UserId { get; set; }
        public Guid ShippingAddressId { get; set; }
        public List<OrderItemDto> OrderItems { get; set; }
        public string? DiscountCode { get; set; }
        public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.CashOnDelivery;
        /// <summary>First-touch marketing attribution; transient, never persisted.</summary>
        public OrderAttributionDto? Attribution { get; set; }
    }

    /// <summary>UTMs + click ids + Meta browser ids for Conversions API matching.</summary>
    public class OrderAttributionDto
    {
        public string? UtmSource { get; set; }
        public string? UtmMedium { get; set; }
        public string? UtmCampaign { get; set; }
        public string? UtmContent { get; set; }
        public string? UtmTerm { get; set; }
        public string? Fbclid { get; set; }
        public string? Fbp { get; set; }
        public string? Fbc { get; set; }
    }

    public class OrderItemDto : BaseDto
    {
        public Guid ProductId { get; set; }
        public ProductDto? Product { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
