using System.ComponentModel.DataAnnotations;

namespace ECommerceApp.Domain.Entities
{
    public class PasswordResetToken : EntityBase
    {
        [Required]
        public Guid UserId { get; set; }
        
        [Required]
        [StringLength(500)]
        public string Token { get; set; } = string.Empty;
        
        [StringLength(6)]
        public string? ResetCode { get; set; }
        
        [Required]
        public DateTime ExpiryDate { get; set; }
        
        public bool IsUsed { get; set; } = false;
        
        public bool IsRevoked { get; set; } = false;
        
        public DateTime? UsedAt { get; set; }
        
        // Navigation property
        public virtual User User { get; set; } = null!;
        
        // Helper property to check if token is active
        public bool IsActive => !IsUsed && !IsRevoked && ExpiryDate > DateTime.UtcNow;
    }
}