using ECommerceApp.Application.DTOs;
using ECommerceApp.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace ECommerceApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmailController : ControllerBase
    {
        private readonly IEmailService _emailService;
        private readonly ILogger<EmailController> _logger;

        public EmailController(IEmailService emailService, ILogger<EmailController> logger)
        {
            _emailService = emailService;
            _logger = logger;
        }

        [HttpPost("contact")]
        [AllowAnonymous]
        [EnableRateLimiting("ContactFormPolicy")] // حماية من الإرسال المتكرر
        public async Task<IActionResult> SendContactForm([FromBody] ContactEmailDto contactDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var result = await _emailService.SendContactFormEmailAsync(contactDto);
                
                if (result.Success)
                {
                    _logger.LogInformation("Contact form email sent successfully from {Email}", contactDto.Email);
                    return Ok(new { success = true, message = "تم إرسال رسالتك بنجاح" });
                }
                else
                {
                    _logger.LogWarning("Failed to send contact form email from {Email}: {Error}", contactDto.Email, result.Message);
                    return BadRequest(new { success = false, message = result.Message });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while processing contact form from {Email}", contactDto?.Email);
                return StatusCode(500, new { success = false, message = "حدث خطأ في الخادم" });
            }
        }

        [HttpPost("welcome")]
        [Authorize] // يتطلب تسجيل دخول
        public async Task<IActionResult> SendWelcomeEmail([FromBody] WelcomeEmailRequest request)
        {
            try
            {
                var result = await _emailService.SendWelcomeEmailAsync(request.Email, request.Name);
                
                if (result.Success)
                {
                    return Ok(new { success = true, message = "تم إرسال بريد الترحيب" });
                }
                else
                {
                    return BadRequest(new { success = false, message = result.Message });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while sending welcome email to {Email}", request?.Email);
                return StatusCode(500, new { success = false, message = "حدث خطأ في الخادم" });
            }
        }

        [HttpPost("order-confirmation")]
        [Authorize]
        public async Task<IActionResult> SendOrderConfirmation([FromBody] OrderConfirmationEmailRequest request)
        {
            try
            {
                var result = await _emailService.SendOrderConfirmationEmailAsync(
                    request.Email, 
                    request.Name, 
                    request.OrderNumber);
                
                if (result.Success)
                {
                    return Ok(new { success = true, message = "تم إرسال تأكيد الطلب" });
                }
                else
                {
                    return BadRequest(new { success = false, message = result.Message });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while sending order confirmation to {Email}", request?.Email);
                return StatusCode(500, new { success = false, message = "حدث خطأ في الخادم" });
            }
        }

        [HttpPost("password-reset")]
        [AllowAnonymous]
        [EnableRateLimiting("PasswordResetPolicy")]
        public async Task<IActionResult> SendPasswordReset([FromBody] PasswordResetEmailRequest request)
        {
            try
            {
                var result = await _emailService.SendPasswordResetEmailAsync(
                    request.Email, 
                    request.Name, 
                    request.ResetToken);
                
                if (result.Success)
                {
                    return Ok(new { success = true, message = "تم إرسال رابط إعادة تعيين كلمة المرور" });
                }
                else
                {
                    return BadRequest(new { success = false, message = result.Message });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while sending password reset email to {Email}", request?.Email);
                return StatusCode(500, new { success = false, message = "حدث خطأ في الخادم" });
            }
        }

        [HttpPost("password-reset-with-code")]
        [AllowAnonymous]
        [EnableRateLimiting("PasswordResetPolicy")]
        public async Task<IActionResult> SendPasswordResetWithCode([FromBody] PasswordResetWithCodeEmailRequest request)
        {
            try
            {
                var result = await _emailService.SendPasswordResetWithCodeEmailAsync(
                    request.Email, 
                    request.Name, 
                    request.ResetCode,
                    request.ResetToken);
                
                if (result.Success)
                {
                    return Ok(new { success = true, message = "تم إرسال كود ورابط إعادة تعيين كلمة المرور" });
                }
                else
                {
                    return BadRequest(new { success = false, message = result.Message });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while sending password reset with code email to {Email}", request?.Email);
                return StatusCode(500, new { success = false, message = "حدث خطأ في الخادم" });
            }
        }
    }

    // Request DTOs
    public class WelcomeEmailRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
    }

    public class OrderConfirmationEmailRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string OrderNumber { get; set; } = string.Empty;
    }

    public class PasswordResetEmailRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string ResetToken { get; set; } = string.Empty;
    }

    public class PasswordResetWithCodeEmailRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string ResetCode { get; set; } = string.Empty;
        public string ResetToken { get; set; } = string.Empty;
    }
}