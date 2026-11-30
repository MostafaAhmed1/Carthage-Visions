using ECommerceApp.Application.Common;
using ECommerceApp.Application.DTOs;
using ECommerceApp.Application.Dtos;
using ECommerceApp.Domain.Enums;

namespace ECommerceApp.Application.Interfaces
{
    public interface IEmailService
    {
        Task<Result<bool>> SendEmailAsync(EmailDto emailDto);
        Task<Result<bool>> SendContactFormEmailAsync(ContactEmailDto contactDto);
        Task<Result<bool>> SendWelcomeEmailAsync(string email, string name);
        Task<Result<bool>> SendOrderConfirmationEmailAsync(string email, string name, string orderNumber);
        Task<Result<bool>> SendPasswordResetEmailAsync(string email, string name, string resetToken);
        Task<Result<bool>> SendPasswordResetWithCodeEmailAsync(string email, string name, string resetCode, string resetToken);
        Task<Result<bool>> SendTemplateEmailAsync(string email, string templateName, Dictionary<string, object> parameters);
        
        // New methods for enhanced email notifications
        Task<Result<bool>> SendOrderStatusUpdateEmailAsync(string email, string name, string orderNumber, OrderStatus newStatus);
        Task<Result<bool>> SendPaymentConfirmationEmailAsync(string email, string name, string orderNumber, decimal amount, PaymentMethod method);
        Task<Result<bool>> SendPaymentFailedEmailAsync(string email, string name, string orderNumber, string errorMessage);
        Task<Result<bool>> SendOrderShippedEmailAsync(string email, string name, string orderNumber, string trackingNumber = null);
        Task<Result<bool>> SendOrderDeliveredEmailAsync(string email, string name, string orderNumber);
        Task<Result<bool>> SendOrderCancelledEmailAsync(string email, string name, string orderNumber, string reason = null);
        Task<Result<bool>> SendLowStockAlertEmailAsync(string productName, int currentStock, int minimumStock);
        Task<Result<bool>> SendNewOrderNotificationToAdminAsync(string orderNumber, string customerName, decimal totalAmount);
        Task<Result<bool>> SendPaymentNotificationToAdminAsync(string orderNumber, string customerName, decimal amount, PaymentMethod method, string reference);
        Task<Result<bool>> SendPaymentFailureNotificationToAdminAsync(string orderNumber, string customerName, string errorMessage);
        Task<Result<bool>> SendDirectTransferProofNotificationToAdminAsync(string orderNumber, string customerName, decimal amount);
        Task<Result<bool>> SendPasswordChangedConfirmationEmailAsync(string email, string name);
        Task<Result<bool>> SendAccountActivationEmailAsync(string email, string name, string activationToken);
    }
}