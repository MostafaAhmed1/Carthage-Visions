using ECommerceApp.Application.Common;
using ECommerceApp.Application.Dtos;

namespace ECommerceApp.WebSite.Services.Payments;

public interface IPaymentClientService
{
    Task<Result<List<PaymentDto>>> GetUserPaymentsAsync(Guid userId);
    Task<Result<string>> CreatePaymentAsync(OrderDto order);
    Task<Result<PaymentDto>> VerifyPaymentAsync(string transactionRef);

}