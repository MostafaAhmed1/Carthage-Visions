using ECommerceApp.Application.Dtos;
using ECommerceApp.Domain.Enums;

namespace ECommerceApp.Application.Interfaces;

public interface IPaymentService
{
    Task<PaymentDto> ProcessPaymentAsync(Guid orderId, PaymentMethod method, decimal amount);
    Task<PaymentDto> GetPaymentStatusAsync(string transactionId);
    Task<PaymentDto> RefundPaymentAsync(string transactionId);
}