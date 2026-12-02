using System.ComponentModel.DataAnnotations;

namespace ECommerceApp.Application.Dtos.Auth
{
    public class LoginDto
    {
        [Required(ErrorMessage = "البريد الإلكتروني أو رقم الهاتف مطلوب")]
        public string EmailOrPhone { get; set; }

        [Required(ErrorMessage = "كلمة المرور مطلوبة")]
        [MinLength(6, ErrorMessage = "كلمة المرور يجب أن تكون على الأقل 6 أحرف")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*[^\w\d\s])(?=.*[\d])(?=.*[^\w\d\s]).{6,}$",
            ErrorMessage = "كلمة المرور يجب أن تحتوي على حرف كبير، حرف صغير، رقم، ورمز خاص.")]
        public string Password { get; set; }
    }
}
