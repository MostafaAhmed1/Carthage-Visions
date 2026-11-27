using System.ComponentModel.DataAnnotations;

namespace ECommerceApp.API.ViewModels
{
    public class CreateDirectTransferModel
    {
        [Required(ErrorMessage = "معرف الطلب مطلوب")]
        public Guid OrderId { get; set; }

        [Required(ErrorMessage = "عنوان المحفظة مطلوب")]
        public Guid WalletId { get; set; } = Guid.Empty;

        public Guid? UserId { get; set; } = Guid.Empty;

        [Required(ErrorMessage = "المبلغ مطلوب")]
        [Range(0.01, double.MaxValue, ErrorMessage = "المبلغ يجب أن يكون أكبر من صفر")]
        public decimal Amount { get; set; }

        public string? CustomerNotes { get; set; } = string.Empty;
    }
}
