using System.ComponentModel.DataAnnotations;

namespace ECommerceApp.Application.Dtos.Auth
{
    public class VerifyResetCodeDto
    {
        [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
        [EmailAddress(ErrorMessage = "البريد الإلكتروني غير صحيح")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "كود التحقق مطلوب")]
        [StringLength(6, MinimumLength = 6, ErrorMessage = "كود التحقق يجب أن يكون 6 أرقام")]
        public string ResetCode { get; set; } = string.Empty;
    }
}