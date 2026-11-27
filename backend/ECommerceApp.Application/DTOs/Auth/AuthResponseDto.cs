namespace ECommerceApp.Application.Dtos.Auth
{
    public class AuthResponseDto
    {
        public string Token { get; set; }
        public string RefreshToken { get; set; }
        public DateTime IssuedAt { get; set; }
        public DateTime Expiration { get; set; }
        public UserDto User { get; set; }
    }
}