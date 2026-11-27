using ECommerceApp.Application.Dtos.Auth;
using ECommerceApp.Application.Dtos;
using ECommerceApp.Application.Interfaces;
using ECommerceApp.Application.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<ActionResult<AuthResponseDto>> Register(CreateUserDto registerDto)
        {
            try
            {
                var response = await _authService.RegisterAsync(registerDto);
                return Ok(response);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<AuthResponseDto>> Login(LoginDto loginDto)
        {
            try
            {
                var response = await _authService.LoginAsync(loginDto);
                return Ok(response);
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized();
            }
        }

        [HttpPost("refresh-token")]
        public async Task<ActionResult<AuthResponseDto>> RefreshToken([FromBody] string refreshToken)
        {
            try
            {
                var response = await _authService.RefreshTokenAsync(refreshToken);
                return Ok(response);
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized();
            }
        }

        [HttpPost("revoke-token")]
        [Authorize]
        public async Task<ActionResult> RevokeToken([FromBody] string refreshToken)
        {
            var result = await _authService.RevokeTokenAsync(refreshToken);
            if (!result.Data) return BadRequest();
            return NoContent();
        }

        [HttpPost("forgot-password")]
        [AllowAnonymous]
        public async Task<ActionResult> ForgotPassword([FromBody] ForgotPasswordDto forgotPasswordDto)
        {
            try
            {
                var result = await _authService.ForgotPasswordAsync(forgotPasswordDto);
                if (result.Success)
                {
                    return Ok(Result<bool>.SuccessResult(result.Data));
                }
                return BadRequest(Result<bool>.FailureResult(result.Message));
            }
            catch (Exception ex)
            {
                return StatusCode(500, Result<bool>.FailureResult($"حدث خطأ: {ex.Message}"));
            }
        }

        [HttpPost("verify-reset-code")]
        [AllowAnonymous]
        public async Task<ActionResult> VerifyResetCode([FromBody] VerifyResetCodeDto verifyResetCodeDto)
        {
            try
            {
                var result = await _authService.VerifyResetCodeAsync(verifyResetCodeDto);
                if (result.Success)
                {
                    return Ok(Result<bool>.SuccessResult(result.Data));
                }
                return BadRequest(Result<bool>.FailureResult(result.Message));
            }
            catch (Exception ex)
            {
                return StatusCode(500, Result<bool>.FailureResult($"حدث خطأ: {ex.Message}"));
            }
        }

        [HttpPost("reset-password")]
        [AllowAnonymous]
        public async Task<ActionResult> ResetPassword([FromBody] ResetPasswordDto resetPasswordDto)
        {
            try
            {
                var result = await _authService.ResetPasswordAsync(resetPasswordDto);
                if (result.Success)
                {
                    return Ok(Result<bool>.SuccessResult(result.Data));
                }
                return BadRequest(Result<bool>.FailureResult(result.Message));
            }
            catch (Exception ex)
            {
                return StatusCode(500, Result<bool>.FailureResult($"حدث خطأ: {ex.Message}"));
            }
        }

        [HttpPost("reset-password-with-token")]
        [AllowAnonymous]
        public async Task<ActionResult> ResetPasswordWithToken([FromBody] ResetPasswordWithTokenDto resetPasswordWithTokenDto)
        {
            try
            {
                var result = await _authService.ResetPasswordWithTokenAsync(resetPasswordWithTokenDto);
                if (result.Success)
                {
                    return Ok(Result<bool>.SuccessResult(result.Data));
                }
                return BadRequest(Result<bool>.FailureResult(result.Message));
            }
            catch (Exception ex)
            {
                return StatusCode(500, Result<bool>.FailureResult($"حدث خطأ: {ex.Message}"));
            }
        }
    }
}