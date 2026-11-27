using System;
using ECommerceApp.Domain.Enums;

namespace ECommerceApp.Domain.Entities;

public class Payment : EntityBase
{
    public Guid? OrderId { get; set; }
    public Order? Order { get; set; }
    public string TransactionId { get; set; }
    public decimal Amount { get; set; }
    public PaymentStatus Status { get; set; }
    public PaymentMethod Method { get; set; }
    public string Currency { get; set; } = "OMR";
    public DateTime? ProcessedAt { get; set; }
    public string? ErrorMessage { get; set; }
    public string? ProviderReference { get; set; }
}