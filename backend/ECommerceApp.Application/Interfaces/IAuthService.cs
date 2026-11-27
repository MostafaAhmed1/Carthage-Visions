using ECommerceApp.Application.Common;
using ECommerceApp.Application.Dtos;
using ECommerceApp.Application.Dtos.Auth;

namespace ECommerceApp.Application.Interfaces
{
    public interface IAuthService
    {
        Task<Result<AuthResponseDto>> LoginAsync(LoginDto loginDto);
        Task<Result<AuthResponseDto>> RegisterAsync(CreateUserDto registerDto);
        Task<Result<AuthResponseDto>> RefreshTokenAsync(string refreshToken);
        Task<Result<bool>> RevokeTokenAsync(string refreshToken);
        
        // Password Reset Methods
        Task<Result<bool>> ForgotPasswordAsync(ForgotPasswordDto forgotPasswordDto);
        Task<Result<bool>> VerifyResetCodeAsync(VerifyResetCodeDto verifyResetCodeDto);
        Task<Result<bool>> ResetPasswordAsync(ResetPasswordDto resetPasswordDto);
        Task<Result<bool>> ResetPasswordWithTokenAsync(ResetPasswordWithTokenDto resetPasswordWithTokenDto);
    }
}