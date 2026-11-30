namespace ECommerceApp.Domain.Entities;

/// <summary>
/// Server-authoritative session row. The browser cookie is only an opaque carrier
/// for <see cref="Sid"/>; role, language and revision are trusted only from this row.
/// </summary>
public class Session : EntityBase
{
    public string Sid { get; set; } = string.Empty;
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public string Role { get; set; } = "Customer";
    public string Lang { get; set; } = "ar";
    public string Revision { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}
