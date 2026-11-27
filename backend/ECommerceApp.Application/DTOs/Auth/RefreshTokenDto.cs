namespace ECommerceApp.Application.Dtos.Auth;

public class RefreshTokenDto
{
    public string Token { get; set; }
    public DateTime ExpiryDate { get; set; }
    public bool IsRevoked { get; set; }
    public bool IsUsed { get; set; }
    public bool IsActive => !IsRevoked && !IsUsed && ExpiryDate > DateTime.UtcNow;
}