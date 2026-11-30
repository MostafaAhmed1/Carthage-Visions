namespace ECommerceApp.Application.Dtos.Auth;

/// <summary>
/// The signed-by-the-server view of a session. Clients may cache it but never
/// derive role, language or destination from local storage.
/// </summary>
public class SessionSnapshotDto
{
    public Guid UserId { get; set; }
    public string Role { get; set; } = "Customer";
    public string Lang { get; set; } = "ar";
    public string Revision { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}

public class SessionTicketDto : SessionSnapshotDto
{
    public string Sid { get; set; } = string.Empty;
}

public class SessionLanguageDto
{
    public string Lang { get; set; } = "ar";
}
