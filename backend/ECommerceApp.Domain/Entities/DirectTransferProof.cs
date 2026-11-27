using ECommerceApp.Domain.Enums;

namespace ECommerceApp.Domain.Entities;

public class DirectTransferProof : EntityBase
{
    public Guid OrderId { get; set; }
    public Guid WalletId { get; set; }
    public Guid UserId { get; set; }
    public decimal Amount { get; set; }
    public string ProofImagePath { get; set; } = string.Empty;
    public string CustomerNotes { get; set; } = string.Empty;
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    public DateTime? VerifiedAt { get; set; }
    public string? AdminNotes { get; set; }
    
    // Navigation properties
    public User User { get; set; } = null!;
    public Order Order { get; set; } = null!;
    public DirectTransferWallet Wallet { get; set; } = null!;
}