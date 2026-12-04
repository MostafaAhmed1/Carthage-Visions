namespace ECommerceApp.Application.Interfaces;

/// <summary>
/// Meta Conversions API sender. Fire-and-forget: failures are logged and never
/// break checkout. Deduplication with the browser Pixel uses the same event_id
/// the storefront sends with its Purchase/Lead events.
/// </summary>
public interface IMetaConversionsService
{
    Task TrackPurchaseAsync(
        string orderNumber,
        decimal value,
        string currency,
        string? eventId = null,
        string? userEmail = null,
        string? userPhone = null,
        string? fbp = null,
        string? fbc = null,
        CancellationToken cancellationToken = default);
}
