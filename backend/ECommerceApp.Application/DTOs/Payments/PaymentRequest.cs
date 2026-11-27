namespace ECommerceApp.Application.Dtos;

/// <summary>
/// Provider-neutral checkout request. The gateway itself is selected by the server.
/// </summary>
public class PaymentRequest
{
    public string CartId { get; set; } = Guid.NewGuid().ToString();
    public string Description { get; set; } = "Order payment";
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "OMR";
    public string CallbackUrl { get; set; } = string.Empty;
    public string ReturnUrl { get; set; } = string.Empty;
}
