using ECommerceApp.Application.Common;
using ECommerceApp.Application.Dtos.Auth;
using ECommerceApp.Application.Dtos;

namespace ECommerceApp.WebSite.Services.Auth;


public interface IAuthClientService
{
    Task<Result<AuthResponseDto>> RegisterAsync(CreateUserDto model);
    Task<Result<AuthResponseDto>> LoginAsync(LoginDto model);
    Task LogoutAsync();
    Task<bool> RefreshTokenAsync();
    
    // Password Reset Methods
    Task<Result<bool>> ForgotPasswordAsync(ForgotPasswordDto model);
    Task<Result<bool>> VerifyResetCodeAsync(VerifyResetCodeDto model);
    Task<Result<bool>> ResetPasswordAsync(ResetPasswordDto model);
    Task<Result<bool>> ResetPasswordWithTokenAsync(ResetPasswordWithTokenDto model);
}
