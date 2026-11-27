using System.ComponentModel.DataAnnotations;
using ECommerceApp.Domain.Enums;
using ECommerceApp.Application.Settings;

namespace ECommerceApp.Application.Dtos;

public class DirectTransferProofDto
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string WalletName { get; set; } = string.Empty;
    public string WalletAddress { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string UserPhone { get; set; } = string.Empty;
    public string UserEmail { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string ProofImagePath { get; set; } = string.Empty;
    public ImageDto? ImageFile { get; set; }
    public string CustomerNotes { get; set; } = string.Empty;
    public PaymentStatus Status { get; set; }
    public DateTime SubmittedAt { get; set; }
    public DateTime? VerifiedAt { get; set; }
    public string? AdminNotes { get; set; }
}

public class CreateDirectTransferProofDto
{
    [Required(ErrorMessage = "معرف الطلب مطلوب")]
    public Guid OrderId { get; set; }

    [Required(ErrorMessage = "عنوان المحفظة مطلوب")]
    public Guid WalletId { get; set; } = Guid.Empty;

    public Guid? UserId { get; set; } = Guid.Empty;

    public CreateImageDto? ImageFile { get; set; }

    [Required(ErrorMessage = "المبلغ مطلوب")]
    [Range(0.01, double.MaxValue, ErrorMessage = "المبلغ يجب أن يكون أكبر من صفر")]
    public decimal Amount { get; set; }
        
    public string? CustomerNotes { get; set; } = string.Empty;
}

// DTOs جديدة لإدارة المحافظ
public class CreateWalletAddressDto
{
    [Required(ErrorMessage = "اسم المحفظة مطلوب")]
    public string Name { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "عنوان المحفظة مطلوب")]
    public string Address { get; set; } = string.Empty;
    
    public bool IsActive { get; set; } = true;
}

public class UpdateWalletAddressDto
{
    [Required(ErrorMessage = "معرف المحفظة مطلوب")]
    public Guid Id { get; set; }
    
    [Required(ErrorMessage = "اسم المحفظة مطلوب")]
    public string Name { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "عنوان المحفظة مطلوب")]
    public string Address { get; set; } = string.Empty;
    
    public bool IsActive { get; set; } = true;
}

public class WalletAddressDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}
