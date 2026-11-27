namespace ECommerceApp.Domain.Entities;

/// <summary>
/// Persistent replay protection for money-moving POST operations.
/// A successful response is cached so a double-click can never create a second order or payment session.
/// </summary>
public class IdempotencyRecord
{
    public Guid Id { get; set; }
    public string Scope { get; set; } = string.Empty;
    public string Key { get; set; } = string.Empty;
    public int StatusCode { get; set; }
    public string ResponseJson { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
