namespace ECommerceApp.Application.Dtos.Auth;

/// <summary>
/// Server record explaining why a request could not be trusted. It is always
/// keyed by the X-Request-Id the client sent, never by a browser-stored key.
/// </summary>
public class TrustBreakEventDto
{
    public string RequestId { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public string Revision { get; set; } = string.Empty;
    public DateTime OccurredAtUtc { get; set; }
    public bool Trusted { get; set; }
}
