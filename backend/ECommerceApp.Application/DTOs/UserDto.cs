using System.ComponentModel.DataAnnotations;
using ECommerceApp.Application.Dtos.Auth;
using ECommerceApp.Application.Dtos.Common;
using ECommerceApp.Domain.Enums;

namespace ECommerceApp.Application.Dtos
{
    public class UserDto : BaseDto
    {
        public string FirstName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public UserRole Role { get; set; }
        public List<AddressDto> Addresses { get; set; }
        public string PasswordHash { get; set; }  // Added for password verification
        public List<RefreshTokenDto> RefreshTokens { get; set; } // Added for refresh token support
    }

    public class CreateUserDto
    {
        [Required]
        [StringLength(50)]
        public string FirstName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [MinLength(6, ErrorMessage = "كلمة المرور يجب أن تكون على الأقل 6 أحرف")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*[^\w\d\s])(?=.*[\d])(?=.*[^\w\d\s]).{6,}$",
    ErrorMessage = "كلمة المرور يجب أن تحتوي على حرف كبير، حرف صغير، رقم، ورمز خاص.")]
        public string Password { get; set; }


        [Compare(nameof(Password), ErrorMessage = "كلمة المرور غير متطابقة")]
        public string ConfirmPassword { get; set; }

        [Phone]
        public string PhoneNumber { get; set; }
    }

    public class UpdateUserDto
    {
        public string FirstName { get; set; }
        public string PhoneNumber { get; set; }
    }

    public class UpdateUserRoleDto
    {
        public bool IsAdmin { get; set; }
    }

    public class AddressDto : BaseDto
    {
        public string Phone { get; set; }
        public string Governorate { get; set; }
        public string City { get; set; }
        public string Street { get; set; }
        public string Country { get; set; } = "عُمان";
        public string? PostalCode { get; set; }
        public string Description { get; set; }
        public bool IsDefault { get; set; }
    }
}