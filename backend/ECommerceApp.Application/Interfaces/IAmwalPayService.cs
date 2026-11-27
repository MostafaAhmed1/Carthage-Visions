using ECommerceApp.Application.Dtos;
using ECommerceApp.Application.Dtos.AmwalPay;

namespace ECommerceApp.Application.Interfaces;

public interface IAmwalPayService
{
    Task<AmwalCheckoutSession> CreateCheckoutSessionAsync(
        Guid orderId,
        decimal amount,
        string description,
        string? customerId);

    Task<AmwalInitializePaymentResponse> InitializePaymentAsync(AmwalInitializePaymentRequest request);

    /// <summary>
    /// Verifies a signed Amwal notification and persists the resulting payment/order state.
    /// </summary>
    Task<AmwalNotificationResult> ProcessNotificationAsync(
        AmwalNotificationSource source,
        IReadOnlyDictionary<string, string> fields);

    /// <summary>
    /// Queries Amwal for the current state of a merchant reference and persists it locally.
    /// </summary>
    Task<PaymentDto?> RefreshPaymentAsync(string merchantReference);

    Task RefundPaymentAsync(string merchantReference, decimal amount);

    bool ValidateSignature(AmwalNotificationSource source, IReadOnlyDictionary<string, string> fields);
}
