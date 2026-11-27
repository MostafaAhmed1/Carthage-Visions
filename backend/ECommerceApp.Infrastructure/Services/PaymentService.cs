using ECommerceApp.Application.Dtos;
using ECommerceApp.Application.Dtos.AmwalPay;
using ECommerceApp.Application.Interfaces;
using ECommerceApp.Domain.Entities;
using ECommerceApp.Domain.Enums;
using ECommerceApp.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace ECommerceApp.Infrastructure.Services;

public class PaymentService : IPaymentService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAmwalPayService _amwalPayService;
    private readonly ILogger<PaymentService> _logger;

    public PaymentService(
        IUnitOfWork unitOfWork,
        IAmwalPayService amwalPayService,
        ILogger<PaymentService> logger)
    {
        _unitOfWork = unitOfWork;
        _amwalPayService = amwalPayService;
        _logger = logger;
    }

    public async Task<PaymentDto> ProcessPaymentAsync(Guid orderId, PaymentMethod method, decimal amount)
    {
        if (method != PaymentMethod.AmwalPay)
            throw new NotSupportedException($"Payment method {method} has no live provider integration.");

        var order = await _unitOfWork.Orders.GetByIdAsync(orderId)
                    ?? throw new ApplicationException("Order not found.");

        // The stored order total is authoritative.
        await _amwalPayService.CreateCheckoutSessionAsync(orderId, order.TotalAmount, $"Order {order.OrderNumber ?? orderId.ToString()}", order.UserId.ToString());

        var payment = await _unitOfWork.Payments.GetFirstOrDefaultAsync(p =>
            p.OrderId == orderId && p.Method == PaymentMethod.AmwalPay && p.Status == PaymentStatus.Pending);

        return payment == null
            ? throw new ApplicationException("AmwalPay payment session was not persisted.")
            : new PaymentDto
            {
                Id = payment.Id,
                OrderId = payment.OrderId ?? Guid.Empty,
                TransactionId = payment.TransactionId,
                Amount = payment.Amount,
                Status = payment.Status,
                Method = payment.Method,
                Currency = payment.Currency,
                ProcessedAt = payment.ProcessedAt,
                ErrorMessage = payment.ErrorMessage,
                ProviderReference = payment.ProviderReference
            };
    }

    public async Task<PaymentDto> GetPaymentStatusAsync(string transactionId)
    {
        var payment = await _amwalPayService.RefreshPaymentAsync(transactionId)
                      ?? throw new ApplicationException("Payment not found.");

        _logger.LogInformation("Payment {TransactionId} status: {Status}", transactionId, payment.Status);
        return payment;
    }

    public async Task<PaymentDto> RefundPaymentAsync(string transactionId)
    {
        await _amwalPayService.RefundPaymentAsync(transactionId, 0);
        return await _amwalPayService.RefreshPaymentAsync(transactionId)
               ?? throw new ApplicationException("Payment not found after refund request.");
    }
}
