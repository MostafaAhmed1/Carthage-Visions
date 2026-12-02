using ECommerceApp.Application.Common;
using ECommerceApp.Application.DTOs;
using ECommerceApp.Application.Interfaces;
using ECommerceApp.Domain.Entities;
using ECommerceApp.Domain.Enums;
using ECommerceApp.Infrastructure.Data;
using FluentEmail.Core;
using FluentEmail.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Globalization;
using System.Net;
using System.Net.Sockets;

namespace ECommerceApp.Infrastructure.Services
{
    public class EmailService : IEmailService
    {
        private static readonly CultureInfo MoneyCulture = CultureInfo.GetCultureInfo("ar-OM");
        private static string Money(decimal amount) => amount.ToString("C", MoneyCulture);

        private readonly IFluentEmail _fluentEmail;
        private readonly ILogger<EmailService> _logger;
        private readonly IConfiguration _configuration;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly string _fromEmail;
        private readonly string _fromName;

        public EmailService(
            IFluentEmail fluentEmail,
            ILogger<EmailService> logger,
            IConfiguration configuration,
            IServiceScopeFactory scopeFactory)
        {
            _fluentEmail = fluentEmail;
            _logger = logger;
            _configuration = configuration;
            _scopeFactory = scopeFactory;
            _fromEmail = _configuration["EmailSettings:FromEmail"] ?? "contact@example.com";
            _fromName = _configuration["EmailSettings:FromName"] ?? "Carthage Visions";
        }

        private async Task<(string Email, bool Enabled)> GetOwnerRecipientAsync(
            OwnerNotificationKind kind,
            CancellationToken cancellationToken = default)
        {
            var email = _configuration["EmailSettings:AdminEmail"];
            if (string.IsNullOrWhiteSpace(email)) email = "carthage.consult9@gmail.com";
            var enabled = true;

            try
            {
                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var settings = await db.StorePaymentSettings
                    .AsNoTracking()
                    .OrderByDescending(s => s.UpdatedAt)
                    .FirstOrDefaultAsync(cancellationToken);

                if (settings == null) return (email.Trim(), enabled);

                if (!string.IsNullOrWhiteSpace(settings.NotificationEmail))
                    email = settings.NotificationEmail.Trim();

                enabled = kind switch
                {
                    OwnerNotificationKind.Order => settings.OrderNotificationsEnabled,
                    OwnerNotificationKind.Payment => settings.PaymentNotificationsEnabled,
                    OwnerNotificationKind.Stock => settings.LowStockNotificationsEnabled,
                    _ => true,
                };
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Could not read owner notification settings; using configured recipient.");
            }

            return (email.Trim(), enabled);
        }

        private enum OwnerNotificationKind
        {
            Order,
            Payment,
            Stock,
        }

        public async Task<Result<bool>> SendEmailAsync(EmailDto emailDto)
        {
            try
            {
                var email = _fluentEmail
                    .SetFrom(_fromEmail, _fromName)
                    .To(emailDto.To, emailDto.ToName)
                    .Subject(emailDto.Subject);

                if (emailDto.IsHtml)
                {
                    email.Body(emailDto.Body, true);
                }
                else
                {
                    email.Body(emailDto.Body);
                }

                // Add CC recipients
                if (emailDto.Cc?.Any() == true)
                {
                    foreach (var cc in emailDto.Cc)
                    {
                        email.CC(cc);
                    }
                }

                // Add BCC recipients
                if (emailDto.Bcc?.Any() == true)
                {
                    foreach (var bcc in emailDto.Bcc)
                    {
                        email.BCC(bcc);
                    }
                }

                // Add attachments
                if (emailDto.Attachments?.Any() == true)
                {
                    foreach (var attachment in emailDto.Attachments)
                    {
                        if (File.Exists(attachment.Value))
                        {
                            email.AttachFromFilename(attachment.Value, attachment.Key);
                        }
                    }
                }

                var response = await email.SendAsync();

                if (response.Successful)
                {
                    _logger.LogInformation("Email sent successfully to {Email}", emailDto.To);
                    return Result<bool>.SuccessResult(true);
                }
                else
                {
                    var errors = string.Join(", ", response.ErrorMessages);
                    _logger.LogError("Failed to send email to {Email}. Errors: {Errors}", emailDto.To, errors);
                    return Result<bool>.FailureResult($"فشل في إرسال البريد الإلكتروني: {errors}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while sending email to {Email}", emailDto.To);
                return Result<bool>.FailureResult("حدث خطأ أثناء إرسال البريد الإلكتروني");
            }
        }

        public async Task<Result<bool>> SendContactFormEmailAsync(ContactEmailDto contactDto)
        {
            try
            {
                var owner = await GetOwnerRecipientAsync(OwnerNotificationKind.Order);
                if (!owner.Enabled) return Result<bool>.SuccessResult(true);

                var emailBody = $@"
                <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px; background-color: #f8f9fa;'>
                    <div style='background-color: white; padding: 30px; border-radius: 10px; box-shadow: 0 2px 10px rgba(0,0,0,0.1);'>
                        <h2 style='color: #16a34a; text-align: center; margin-bottom: 30px;'>رسالة جديدة من نموذج الاتصال</h2>
                        
                        <div style='background-color: #f1f5f9; padding: 20px; border-radius: 8px; margin-bottom: 20px;'>
                            <h3 style='color: #334155; margin-top: 0;'>معلومات المرسل:</h3>
                            <p><strong>الاسم:</strong> {contactDto.Name}</p>
                            <p><strong>البريد الإلكتروني:</strong> {contactDto.Email}</p>
                            <p><strong>تاريخ الإرسال:</strong> {contactDto.CreatedAt:yyyy-MM-dd HH:mm}</p>
                        </div>
                        
                        <div style='background-color: #f8fafc; padding: 20px; border-radius: 8px;'>
                            <h3 style='color: #334155; margin-top: 0;'>الرسالة:</h3>
                            <p style='line-height: 1.6; color: #475569;'>{contactDto.Message}</p>
                        </div>
                        
                        <div style='text-align: center; margin-top: 30px; padding-top: 20px; border-top: 1px solid #e2e8f0;'>
                            <p style='color: #64748b; font-size: 14px;'>تم إرسال هذه الرسالة من نموذج الاتصال في موقع قرطاج فيجن</p>
                        </div>
                    </div>
                </div>";

                var emailDto = new EmailDto
                {
                    To = owner.Email,
                    Subject = $"رسالة جديدة من {contactDto.Name} - قرطاج فيجن",
                    Body = emailBody,
                    IsHtml = true
                };

                return await SendEmailAsync(emailDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while sending contact form email");
                return Result<bool>.FailureResult("حدث خطأ أثناء إرسال رسالة الاتصال");
            }
        }

        public async Task<Result<bool>> SendWelcomeEmailAsync(string email, string name)
        {
            try
            {
                var emailBody = $@"
                <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px; background-color: #f8f9fa;'>
                    <div style='background-color: white; padding: 30px; border-radius: 10px; box-shadow: 0 2px 10px rgba(0,0,0,0.1);'>
                        <div style='text-align: center; margin-bottom: 30px;'>
                            <h1 style='color: #16a34a; margin-bottom: 10px;'>مرحباً بك في قرطاج فيجن!</h1>
                            <p style='color: #64748b; font-size: 18px;'>أهلاً وسهلاً {name}</p>
                        </div>
                        
                        <div style='background-color: #f0fdf4; padding: 20px; border-radius: 8px; border-left: 4px solid #16a34a; margin-bottom: 20px;'>
                            <p style='margin: 0; color: #166534; font-weight: 500;'>شكراً لانضمامك إلى عائلة قرطاج فيجن!</p>
                        </div>
                        
                        <p style='line-height: 1.6; color: #475569; margin-bottom: 20px;'>
                            نحن سعداء لوجودك معنا. يمكنك الآن الاستمتاع بتجربة التسوق الرائعة واستكشاف مجموعتنا المتنوعة من المنتجات عالية الجودة.
                        </p>
                        
                        <div style='text-align: center; margin: 30px 0;'>
                            <a href='#' style='background-color: #16a34a; color: white; padding: 12px 30px; text-decoration: none; border-radius: 6px; font-weight: 500;'>ابدأ التسوق الآن</a>
                        </div>
                        
                        <div style='text-align: center; margin-top: 30px; padding-top: 20px; border-top: 1px solid #e2e8f0;'>
                            <p style='color: #64748b; font-size: 14px; margin: 0;'>فريق قرطاج فيجن</p>
                        </div>
                    </div>
                </div>";

                var emailDto = new EmailDto
                {
                    To = email,
                    ToName = name,
                    Subject = "مرحباً بك في قرطاج فيجن - أهلاً وسهلاً!",
                    Body = emailBody,
                    IsHtml = true
                };

                return await SendEmailAsync(emailDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while sending welcome email to {Email}", email);
                return Result<bool>.FailureResult("حدث خطأ أثناء إرسال بريد الترحيب");
            }
        }

        public async Task<Result<bool>> SendOrderConfirmationEmailAsync(string email, string name, string orderNumber)
        {
            try
            {
                var emailBody = $@"
                <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px; background-color: #f8f9fa;'>
                    <div style='background-color: white; padding: 30px; border-radius: 10px; box-shadow: 0 2px 10px rgba(0,0,0,0.1);'>
                        <div style='text-align: center; margin-bottom: 30px;'>
                            <h1 style='color: #16a34a; margin-bottom: 10px;'>تأكيد الطلب</h1>
                            <p style='color: #64748b; font-size: 18px;'>شكراً لك {name}</p>
                        </div>
                        
                        <div style='background-color: #f0fdf4; padding: 20px; border-radius: 8px; border-left: 4px solid #16a34a; margin-bottom: 20px;'>
                            <p style='margin: 0; color: #166534; font-weight: 500;'>تم استلام طلبك بنجاح!</p>
                        </div>
                        
                        <div style='background-color: #f8fafc; padding: 20px; border-radius: 8px; margin-bottom: 20px;'>
                            <h3 style='color: #334155; margin-top: 0;'>تفاصيل الطلب:</h3>
                            <p><strong>رقم الطلب:</strong> {orderNumber}</p>
                            <p><strong>تاريخ الطلب:</strong> {DateTime.Now:yyyy-MM-dd HH:mm}</p>
                        </div>
                        
                        <p style='line-height: 1.6; color: #475569; margin-bottom: 20px;'>
                            سيتم معالجة طلبك في أقرب وقت ممكن. ستتلقى إشعاراً آخر عند شحن طلبك.
                        </p>
                        
                        <div style='text-align: center; margin-top: 30px; padding-top: 20px; border-top: 1px solid #e2e8f0;'>
                            <p style='color: #64748b; font-size: 14px; margin: 0;'>شكراً لاختيارك قرطاج فيجن</p>
                        </div>
                    </div>
                </div>";

                var emailDto = new EmailDto
                {
                    To = email,
                    ToName = name,
                    Subject = $"تأكيد الطلب #{orderNumber} - قرطاج فيجن",
                    Body = emailBody,
                    IsHtml = true
                };

                return await SendEmailAsync(emailDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while sending order confirmation email to {Email}", email);
                return Result<bool>.FailureResult("حدث خطأ أثناء إرسال بريد تأكيد الطلب");
            }
        }

        public async Task<Result<bool>> SendPasswordResetEmailAsync(string email, string name, string resetToken)
        {
            try
            {
                var resetUrl = $"{_configuration["AppSettings:BaseUrl"]}/reset-password?token={resetToken}";
                
                var emailBody = $@"
                <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px; background-color: #f8f9fa;'>
                    <div style='background-color: white; padding: 30px; border-radius: 10px; box-shadow: 0 2px 10px rgba(0,0,0,0.1);'>
                        <div style='text-align: center; margin-bottom: 30px;'>
                            <h1 style='color: #dc2626; margin-bottom: 10px;'>إعادة تعيين كلمة المرور</h1>
                            <p style='color: #64748b; font-size: 18px;'>مرحباً {name}</p>
                        </div>
                        
                        <div style='background-color: #fef2f2; padding: 20px; border-radius: 8px; border-left: 4px solid #dc2626; margin-bottom: 20px;'>
                            <p style='margin: 0; color: #991b1b; font-weight: 500;'>تم طلب إعادة تعيين كلمة المرور لحسابك</p>
                        </div>
                        
                        <p style='line-height: 1.6; color: #475569; margin-bottom: 20px;'>
                            إذا كنت قد طلبت إعادة تعيين كلمة المرور، يرجى النقر على الرابط أدناه لإنشاء كلمة مرور جديدة:
                        </p>
                        
                        <div style='text-align: center; margin: 30px 0;'>
                            <a href='{resetUrl}' style='background-color: #dc2626; color: white; padding: 12px 30px; text-decoration: none; border-radius: 6px; font-weight: 500;'>إعادة تعيين كلمة المرور</a>
                        </div>
                        
                        <div style='background-color: #fffbeb; padding: 15px; border-radius: 6px; border-left: 4px solid #f59e0b; margin-bottom: 20px;'>
                            <p style='margin: 0; color: #92400e; font-size: 14px;'>
                                <strong>تنبيه:</strong> هذا الرابط صالح لمدة 24 ساعة فقط. إذا لم تطلب إعادة تعيين كلمة المرور، يرجى تجاهل هذا البريد.
                            </p>
                        </div>
                        
                        <div style='text-align: center; margin-top: 30px; padding-top: 20px; border-top: 1px solid #e2e8f0;'>
                            <p style='color: #64748b; font-size: 14px; margin: 0;'>فريق الأمان - قرطاج فيجن</p>
                        </div>
                    </div>
                </div>";

                var emailDto = new EmailDto
                {
                    To = email,
                    ToName = name,
                    Subject = "إعادة تعيين كلمة المرور - قرطاج فيجن",
                    Body = emailBody,
                    IsHtml = true
                };

                return await SendEmailAsync(emailDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while sending password reset email to {Email}", email);
                return Result<bool>.FailureResult("حدث خطأ أثناء إرسال بريد إعادة تعيين كلمة المرور");
            }
        }

        public async Task<Result<bool>> SendPasswordResetWithCodeEmailAsync(string email, string name, string resetCode, string resetToken)
        {
            try
            {
                var resetUrl = $"{_configuration["WebsiteBaseUrl"]}/reset-password?token={resetToken}";
                
                var emailBody = $@"
                <div style='direction: rtl; font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px; background-color: #f8f9fa;'>
                    <div style='background-color: white; padding: 30px; border-radius: 10px; box-shadow: 0 2px 10px rgba(0,0,0,0.1);'>
                        <div style='text-align: center; margin-bottom: 30px;'>
                            <h1 style='color: #dc2626; margin-bottom: 10px;'>إعادة تعيين كلمة المرور</h1>
                            <p style='color: #64748b; font-size: 18px;'>مرحباً {name}</p>
                        </div>
                        
                        <div style='background-color: #fef2f2; padding: 20px; border-radius: 8px; border-left: 4px solid #dc2626; margin-bottom: 20px;'>
                            <p style='margin: 0; color: #991b1b; font-weight: 500;'>تم طلب إعادة تعيين كلمة المرور لحسابك</p>
                        </div>
                        
                        <p style='line-height: 1.6; color: #475569; margin-bottom: 20px;'>
                            يمكنك استخدام إحدى الطريقتين التاليتين لإعادة تعيين كلمة المرور:
                        </p>
                        
                        <div style='background-color: #f0f9ff; padding: 20px; border-radius: 8px; border-left: 4px solid #3b82f6; margin-bottom: 20px;'>
                            <h3 style='color: #1e40af; margin-top: 0; margin-bottom: 10px;'>الطريقة الأولى: استخدام الكود</h3>
                            <p style='margin: 0; color: #1e40af;'>كود إعادة التعيين: <strong style='font-size: 24px; letter-spacing: 2px; background-color: #dbeafe; padding: 8px 12px; border-radius: 4px;'>{resetCode}</strong></p>
                            <p style='margin: 10px 0 0 0; color: #64748b; font-size: 14px;'>استخدم هذا الكود في صفحة إعادة تعيين كلمة المرور</p>
                        </div>
                        
                        <div style='background-color: #f0fdf4; padding: 20px; border-radius: 8px; border-left: 4px solid #16a34a; margin-bottom: 20px;'>
                            <h3 style='color: #166534; margin-top: 0; margin-bottom: 10px;'>الطريقة الثانية: استخدام الرابط</h3>
                            <div style='text-align: center; margin: 15px 0;'>
                                <a href='{resetUrl}' style='background-color: #16a34a; color: white; padding: 12px 30px; text-decoration: none; border-radius: 6px; font-weight: 500; display: inline-block;'>إعادة تعيين كلمة المرور</a>
                            </div>
                        </div>
                        
                        <div style='background-color: #fffbeb; padding: 15px; border-radius: 6px; border-left: 4px solid #f59e0b; margin-bottom: 20px;'>
                            <p style='margin: 0; color: #92400e; font-size: 14px;'>
                                <strong>تنبيه:</strong> الكود والرابط صالحان لمدة 15 دقيقة فقط. إذا لم تطلب إعادة تعيين كلمة المرور، يرجى تجاهل هذا البريد.
                            </p>
                        </div>
                        
                        <div style='text-align: center; margin-top: 30px; padding-top: 20px; border-top: 1px solid #e2e8f0;'>
                            <p style='color: #64748b; font-size: 14px; margin: 0;'>فريق الأمان - قرطاج فيجن</p>
                        </div>
                    </div>
                </div>";

                var emailDto = new EmailDto
                {
                    To = email,
                    ToName = name,
                    Subject = "إعادة تعيين كلمة المرور - قرطاج فيجن",
                    Body = emailBody,
                    IsHtml = true
                };

                return await SendEmailAsync(emailDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while sending password reset with code email to {Email}", email);
                return Result<bool>.FailureResult("حدث خطأ أثناء إرسال بريد إعادة تعيين كلمة المرور");
            }
        }

        public async Task<Result<bool>> SendTemplateEmailAsync(string email, string templateName, Dictionary<string, object> parameters)
        {
            try
            {
                // يمكن توسيع هذه الطريقة لاستخدام قوالب Razor
                // للآن سنستخدم قوالب بسيطة
                
                var emailDto = new EmailDto
                {
                    To = email,
                    Subject = "إشعار من قرطاج فيجن",
                    Body = "محتوى القالب سيتم إضافته هنا",
                    IsHtml = true
                };

                return await SendEmailAsync(emailDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while sending template email to {Email}", email);
                return Result<bool>.FailureResult("حدث خطأ أثناء إرسال البريد الإلكتروني");
            }
        }

        public async Task<Result<bool>> SendOrderStatusUpdateEmailAsync(string email, string name, string orderNumber, OrderStatus newStatus)
        {
            try
            {
                var statusText = GetOrderStatusText(newStatus);
                var statusColor = GetOrderStatusColor(newStatus);
                
                var emailBody = $@"
                <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px; background-color: #f8f9fa;'>
                    <div style='background-color: white; padding: 30px; border-radius: 10px; box-shadow: 0 2px 10px rgba(0,0,0,0.1);'>
                        <div style='text-align: center; margin-bottom: 30px;'>
                            <h1 style='color: #16a34a; margin-bottom: 10px;'>تحديث حالة الطلب</h1>
                            <p style='color: #64748b; font-size: 18px;'>مرحباً {name}</p>
                        </div>
                        
                        <div style='background-color: {statusColor}; padding: 20px; border-radius: 8px; margin-bottom: 20px;'>
                            <p style='margin: 0; color: #166534; font-weight: 500; text-align: center;'>تم تحديث حالة طلبك إلى: {statusText}</p>
                        </div>
                        
                        <div style='background-color: #f8fafc; padding: 20px; border-radius: 8px; margin-bottom: 20px;'>
                            <h3 style='color: #334155; margin-top: 0;'>تفاصيل الطلب:</h3>
                            <p><strong>رقم الطلب:</strong> {orderNumber}</p>
                            <p><strong>الحالة الجديدة:</strong> {statusText}</p>
                            <p><strong>تاريخ التحديث:</strong> {DateTime.Now:yyyy-MM-dd HH:mm}</p>
                        </div>
                        
                        <div style='text-align: center; margin-top: 30px; padding-top: 20px; border-top: 1px solid #e2e8f0;'>
                            <p style='color: #64748b; font-size: 14px; margin: 0;'>شكراً لاختيارك قرطاج فيجن</p>
                        </div>
                    </div>
                </div>";

                var emailDto = new EmailDto
                {
                    To = email,
                    ToName = name,
                    Subject = $"تحديث حالة الطلب #{orderNumber} - {statusText}",
                    Body = emailBody,
                    IsHtml = true
                };

                return await SendEmailAsync(emailDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while sending order status update email to {Email}", email);
                return Result<bool>.FailureResult("حدث خطأ أثناء إرسال بريد تحديث حالة الطلب");
            }
        }

        public async Task<Result<bool>> SendPaymentConfirmationEmailAsync(string email, string name, string orderNumber, decimal amount, PaymentMethod method)
        {
            try
            {
                var paymentMethodText = GetPaymentMethodText(method);
                
                var emailBody = $@"
                <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px; background-color: #f8f9fa;'>
                    <div style='background-color: white; padding: 30px; border-radius: 10px; box-shadow: 0 2px 10px rgba(0,0,0,0.1);'>
                        <div style='text-align: center; margin-bottom: 30px;'>
                            <h1 style='color: #16a34a; margin-bottom: 10px;'>تأكيد الدفع</h1>
                            <p style='color: #64748b; font-size: 18px;'>مرحباً {name}</p>
                        </div>
                        
                        <div style='background-color: #f0fdf4; padding: 20px; border-radius: 8px; border-left: 4px solid #16a34a; margin-bottom: 20px;'>
                            <p style='margin: 0; color: #166534; font-weight: 500; text-align: center;'>تم تأكيد دفع طلبك بنجاح!</p>
                        </div>
                        
                        <div style='background-color: #f8fafc; padding: 20px; border-radius: 8px; margin-bottom: 20px;'>
                            <h3 style='color: #334155; margin-top: 0;'>تفاصيل الدفع:</h3>
                            <p><strong>رقم الطلب:</strong> {orderNumber}</p>
                            <p><strong>المبلغ المدفوع:</strong> {Money(amount)}</p>
                            <p><strong>طريقة الدفع:</strong> {paymentMethodText}</p>
                            <p><strong>تاريخ الدفع:</strong> {DateTime.Now:yyyy-MM-dd HH:mm}</p>
                        </div>
                        
                        <p style='line-height: 1.6; color: #475569; margin-bottom: 20px;'>
                            تم استلام دفعتك بنجاح. سيتم معالجة طلبك وشحنه في أقرب وقت ممكن.
                        </p>
                        
                        <div style='text-align: center; margin-top: 30px; padding-top: 20px; border-top: 1px solid #e2e8f0;'>
                            <p style='color: #64748b; font-size: 14px; margin: 0;'>شكراً لاختيارك قرطاج فيجن</p>
                        </div>
                    </div>
                </div>";

                var emailDto = new EmailDto
                {
                    To = email,
                    ToName = name,
                    Subject = $"تأكيد الدفع للطلب #{orderNumber} - قرطاج فيجن",
                    Body = emailBody,
                    IsHtml = true
                };

                return await SendEmailAsync(emailDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while sending payment confirmation email to {Email}", email);
                return Result<bool>.FailureResult("حدث خطأ أثناء إرسال بريد تأكيد الدفع");
            }
        }

        public async Task<Result<bool>> SendPaymentFailedEmailAsync(string email, string name, string orderNumber, string errorMessage)
        {
            try
            {
                var emailBody = $@"
                <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px; background-color: #f8f9fa;'>
                    <div style='background-color: white; padding: 30px; border-radius: 10px; box-shadow: 0 2px 10px rgba(0,0,0,0.1);'>
                        <div style='text-align: center; margin-bottom: 30px;'>
                            <h1 style='color: #dc2626; margin-bottom: 10px;'>فشل في عملية الدفع</h1>
                            <p style='color: #64748b; font-size: 18px;'>مرحباً {name}</p>
                        </div>
                        
                        <div style='background-color: #fef2f2; padding: 20px; border-radius: 8px; border-left: 4px solid #dc2626; margin-bottom: 20px;'>
                            <p style='margin: 0; color: #991b1b; font-weight: 500;'>لم تتم عملية الدفع بنجاح</p>
                        </div>
                        
                        <div style='background-color: #f8fafc; padding: 20px; border-radius: 8px; margin-bottom: 20px;'>
                            <h3 style='color: #334155; margin-top: 0;'>تفاصيل المحاولة:</h3>
                            <p><strong>رقم الطلب:</strong> {orderNumber}</p>
                            <p><strong>سبب الفشل:</strong> {errorMessage}</p>
                            <p><strong>تاريخ المحاولة:</strong> {DateTime.Now:yyyy-MM-dd HH:mm}</p>
                        </div>
                        
                        <p style='line-height: 1.6; color: #475569; margin-bottom: 20px;'>
                            يرجى المحاولة مرة أخرى أو التواصل مع خدمة العملاء للمساعدة.
                        </p>
                        
                        <div style='text-align: center; margin: 30px 0;'>
                            <a href='#' style='background-color: #16a34a; color: white; padding: 12px 30px; text-decoration: none; border-radius: 6px; font-weight: 500;'>إعادة المحاولة</a>
                        </div>
                        
                        <div style='text-align: center; margin-top: 30px; padding-top: 20px; border-top: 1px solid #e2e8f0;'>
                            <p style='color: #64748b; font-size: 14px; margin: 0;'>فريق قرطاج فيجن</p>
                        </div>
                    </div>
                </div>";

                var emailDto = new EmailDto
                {
                    To = email,
                    ToName = name,
                    Subject = $"فشل في دفع الطلب #{orderNumber} - قرطاج فيجن",
                    Body = emailBody,
                    IsHtml = true
                };

                return await SendEmailAsync(emailDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while sending payment failed email to {Email}", email);
                return Result<bool>.FailureResult("حدث خطأ أثناء إرسال بريد فشل الدفع");
            }
        }

        public async Task<Result<bool>> SendOrderShippedEmailAsync(string email, string name, string orderNumber, string trackingNumber = null)
        {
            try
            {
                var trackingInfo = !string.IsNullOrEmpty(trackingNumber) 
                    ? $"<p><strong>رقم التتبع:</strong> {trackingNumber}</p>"
                    : "<p>سيتم إرسال رقم التتبع قريباً</p>";
                
                var emailBody = $@"
                <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px; background-color: #f8f9fa;'>
                    <div style='background-color: white; padding: 30px; border-radius: 10px; box-shadow: 0 2px 10px rgba(0,0,0,0.1);'>
                        <div style='text-align: center; margin-bottom: 30px;'>
                            <h1 style='color: #16a34a; margin-bottom: 10px;'>تم شحن طلبك!</h1>
                            <p style='color: #64748b; font-size: 18px;'>مرحباً {name}</p>
                        </div>
                        
                        <div style='background-color: #f0fdf4; padding: 20px; border-radius: 8px; border-left: 4px solid #16a34a; margin-bottom: 20px;'>
                            <p style='margin: 0; color: #166534; font-weight: 500; text-align: center;'>طلبك في الطريق إليك!</p>
                        </div>
                        
                        <div style='background-color: #f8fafc; padding: 20px; border-radius: 8px; margin-bottom: 20px;'>
                            <h3 style='color: #334155; margin-top: 0;'>تفاصيل الشحن:</h3>
                            <p><strong>رقم الطلب:</strong> {orderNumber}</p>
                            {trackingInfo}
                            <p><strong>تاريخ الشحن:</strong> {DateTime.Now:yyyy-MM-dd}</p>
                        </div>
                        
                        <p style='line-height: 1.6; color: #475569; margin-bottom: 20px;'>
                            تم شحن طلبك وسيصل إليك خلال 2-5 أيام عمل. يمكنك تتبع الشحنة باستخدام رقم التتبع المرفق.
                        </p>
                        
                        <div style='text-align: center; margin-top: 30px; padding-top: 20px; border-top: 1px solid #e2e8f0;'>
                            <p style='color: #64748b; font-size: 14px; margin: 0;'>شكراً لاختيارك قرطاج فيجن</p>
                        </div>
                    </div>
                </div>";

                var emailDto = new EmailDto
                {
                    To = email,
                    ToName = name,
                    Subject = $"تم شحن الطلب #{orderNumber} - قرطاج فيجن",
                    Body = emailBody,
                    IsHtml = true
                };

                return await SendEmailAsync(emailDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while sending order shipped email to {Email}", email);
                return Result<bool>.FailureResult("حدث خطأ أثناء إرسال بريد شحن الطلب");
            }
        }

        public async Task<Result<bool>> SendOrderDeliveredEmailAsync(string email, string name, string orderNumber)
        {
            try
            {
                var emailBody = $@"
                <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px; background-color: #f8f9fa;'>
                    <div style='background-color: white; padding: 30px; border-radius: 10px; box-shadow: 0 2px 10px rgba(0,0,0,0.1);'>
                        <div style='text-align: center; margin-bottom: 30px;'>
                            <h1 style='color: #16a34a; margin-bottom: 10px;'>تم تسليم طلبك!</h1>
                            <p style='color: #64748b; font-size: 18px;'>مرحباً {name}</p>
                        </div>
                        
                        <div style='background-color: #f0fdf4; padding: 20px; border-radius: 8px; border-left: 4px solid #16a34a; margin-bottom: 20px;'>
                            <p style='margin: 0; color: #166534; font-weight: 500; text-align: center;'>تم تسليم طلبك بنجاح!</p>
                        </div>
                        
                        <div style='background-color: #f8fafc; padding: 20px; border-radius: 8px; margin-bottom: 20px;'>
                            <h3 style='color: #334155; margin-top: 0;'>تفاصيل التسليم:</h3>
                            <p><strong>رقم الطلب:</strong> {orderNumber}</p>
                            <p><strong>تاريخ التسليم:</strong> {DateTime.Now:yyyy-MM-dd HH:mm}</p>
                        </div>
                        
                        <p style='line-height: 1.6; color: #475569; margin-bottom: 20px;'>
                            نأمل أن تكون راضياً عن مشترياتك. نقدر ثقتك بنا ونتطلع لخدمتك مرة أخرى.
                        </p>
                        
                        <div style='text-align: center; margin: 30px 0;'>
                            <a href='#' style='background-color: #16a34a; color: white; padding: 12px 30px; text-decoration: none; border-radius: 6px; font-weight: 500;'>قيم تجربتك</a>
                        </div>
                        
                        <div style='text-align: center; margin-top: 30px; padding-top: 20px; border-top: 1px solid #e2e8f0;'>
                            <p style='color: #64748b; font-size: 14px; margin: 0;'>شكراً لاختيارك قرطاج فيجن</p>
                        </div>
                    </div>
                </div>";

                var emailDto = new EmailDto
                {
                    To = email,
                    ToName = name,
                    Subject = $"تم تسليم الطلب #{orderNumber} - قرطاج فيجن",
                    Body = emailBody,
                    IsHtml = true
                };

                return await SendEmailAsync(emailDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while sending order delivered email to {Email}", email);
                return Result<bool>.FailureResult("حدث خطأ أثناء إرسال بريد تسليم الطلب");
            }
        }

        public async Task<Result<bool>> SendOrderCancelledEmailAsync(string email, string name, string orderNumber, string reason = null)
        {
            try
            {
                var reasonText = !string.IsNullOrEmpty(reason) 
                    ? $"<p><strong>سبب الإلغاء:</strong> {reason}</p>"
                    : "";
                
                var emailBody = $@"
                <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px; background-color: #f8f9fa;'>
                    <div style='background-color: white; padding: 30px; border-radius: 10px; box-shadow: 0 2px 10px rgba(0,0,0,0.1);'>
                        <div style='text-align: center; margin-bottom: 30px;'>
                            <h1 style='color: #dc2626; margin-bottom: 10px;'>تم إلغاء الطلب</h1>
                            <p style='color: #64748b; font-size: 18px;'>مرحباً {name}</p>
                        </div>
                        
                        <div style='background-color: #fef2f2; padding: 20px; border-radius: 8px; border-left: 4px solid #dc2626; margin-bottom: 20px;'>
                            <p style='margin: 0; color: #991b1b; font-weight: 500;'>تم إلغاء طلبك</p>
                        </div>
                        
                        <div style='background-color: #f8fafc; padding: 20px; border-radius: 8px; margin-bottom: 20px;'>
                            <h3 style='color: #334155; margin-top: 0;'>تفاصيل الإلغاء:</h3>
                            <p><strong>رقم الطلب:</strong> {orderNumber}</p>
                            {reasonText}
                            <p><strong>تاريخ الإلغاء:</strong> {DateTime.Now:yyyy-MM-dd HH:mm}</p>
                        </div>
                        
                        <p style='line-height: 1.6; color: #475569; margin-bottom: 20px;'>
                            إذا تم دفع مبلغ للطلب، سيتم استرداده خلال 3-7 أيام عمل.
                        </p>
                        
                        <div style='text-align: center; margin: 30px 0;'>
                            <a href='#' style='background-color: #16a34a; color: white; padding: 12px 30px; text-decoration: none; border-radius: 6px; font-weight: 500;'>تصفح المنتجات</a>
                        </div>
                        
                        <div style='text-align: center; margin-top: 30px; padding-top: 20px; border-top: 1px solid #e2e8f0;'>
                            <p style='color: #64748b; font-size: 14px; margin: 0;'>فريق قرطاج فيجن</p>
                        </div>
                    </div>
                </div>";

                var emailDto = new EmailDto
                {
                    To = email,
                    ToName = name,
                    Subject = $"تم إلغاء الطلب #{orderNumber} - قرطاج فيجن",
                    Body = emailBody,
                    IsHtml = true
                };

                return await SendEmailAsync(emailDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while sending order cancelled email to {Email}", email);
                return Result<bool>.FailureResult("حدث خطأ أثناء إرسال بريد إلغاء الطلب");
            }
        }

        public async Task<Result<bool>> SendLowStockAlertEmailAsync(string productName, int currentStock, int minimumStock)
        {
            try
            {
                var owner = await GetOwnerRecipientAsync(OwnerNotificationKind.Stock);
                if (!owner.Enabled) return Result<bool>.SuccessResult(true);

                var emailBody = $@"
                <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px; background-color: #f8f9fa;'>
                    <div style='background-color: white; padding: 30px; border-radius: 10px; box-shadow: 0 2px 10px rgba(0,0,0,0.1);'>
                        <div style='text-align: center; margin-bottom: 30px;'>
                            <h1 style='color: #f59e0b; margin-bottom: 10px;'>تنبيه نفاد المخزون</h1>
                        </div>
                        
                        <div style='background-color: #fffbeb; padding: 20px; border-radius: 8px; border-left: 4px solid #f59e0b; margin-bottom: 20px;'>
                            <p style='margin: 0; color: #92400e; font-weight: 500;'>المخزون منخفض للمنتج التالي</p>
                        </div>
                        
                        <div style='background-color: #f8fafc; padding: 20px; border-radius: 8px; margin-bottom: 20px;'>
                            <h3 style='color: #334155; margin-top: 0;'>تفاصيل المنتج:</h3>
                            <p><strong>اسم المنتج:</strong> {productName}</p>
                            <p><strong>الكمية الحالية:</strong> {currentStock}</p>
                            <p><strong>الحد الأدنى:</strong> {minimumStock}</p>
                            <p><strong>تاريخ التنبيه:</strong> {DateTime.Now:yyyy-MM-dd HH:mm}</p>
                        </div>
                        
                        <p style='line-height: 1.6; color: #475569; margin-bottom: 20px;'>
                            يرجى إعادة تعبئة المخزون في أقرب وقت ممكن لتجنب نفاد المنتج.
                        </p>
                        
                        <div style='text-align: center; margin-top: 30px; padding-top: 20px; border-top: 1px solid #e2e8f0;'>
                            <p style='color: #64748b; font-size: 14px; margin: 0;'>نظام إدارة المخزون - قرطاج فيجن</p>
                        </div>
                    </div>
                </div>";

                var emailDto = new EmailDto
                {
                    To = owner.Email,
                    Subject = $"تنبيه نفاد المخزون - {productName}",
                    Body = emailBody,
                    IsHtml = true
                };

                return await SendEmailAsync(emailDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while sending low stock alert email");
                return Result<bool>.FailureResult("حدث خطأ أثناء إرسال تنبيه نفاد المخزون");
            }
        }

        public async Task<Result<bool>> SendNewOrderNotificationToAdminAsync(string orderNumber, string customerName, decimal totalAmount)
        {
            try
            {
                var owner = await GetOwnerRecipientAsync(OwnerNotificationKind.Order);
                if (!owner.Enabled) return Result<bool>.SuccessResult(true);

                var emailBody = $@"
                <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px; background-color: #f8f9fa;'>
                    <div style='background-color: white; padding: 30px; border-radius: 10px; box-shadow: 0 2px 10px rgba(0,0,0,0.1);'>
                        <div style='text-align: center; margin-bottom: 30px;'>
                            <h1 style='color: #16a34a; margin-bottom: 10px;'>طلب جديد!</h1>
                        </div>
                        
                        <div style='background-color: #f0fdf4; padding: 20px; border-radius: 8px; border-left: 4px solid #16a34a; margin-bottom: 20px;'>
                            <p style='margin: 0; color: #166534; font-weight: 500;'>تم استلام طلب جديد</p>
                        </div>
                        
                        <div style='background-color: #f8fafc; padding: 20px; border-radius: 8px; margin-bottom: 20px;'>
                            <h3 style='color: #334155; margin-top: 0;'>تفاصيل الطلب:</h3>
                            <p><strong>رقم الطلب:</strong> {orderNumber}</p>
                            <p><strong>اسم العميل:</strong> {customerName}</p>
                            <p><strong>إجمالي المبلغ:</strong> {Money(totalAmount)}</p>
                            <p><strong>تاريخ الطلب:</strong> {DateTime.Now:yyyy-MM-dd HH:mm}</p>
                        </div>
                        
                        <div style='text-align: center; margin: 30px 0;'>
                            <a href='#' style='background-color: #16a34a; color: white; padding: 12px 30px; text-decoration: none; border-radius: 6px; font-weight: 500;'>عرض الطلب</a>
                        </div>
                        
                        <div style='text-align: center; margin-top: 30px; padding-top: 20px; border-top: 1px solid #e2e8f0;'>
                            <p style='color: #64748b; font-size: 14px; margin: 0;'>نظام إدارة الطلبات - قرطاج فيجن</p>
                        </div>
                    </div>
                </div>";

                var emailDto = new EmailDto
                {
                    To = owner.Email,
                    Subject = $"طلب جديد #{orderNumber} - {customerName}",
                    Body = emailBody,
                    IsHtml = true
                };

                return await SendEmailAsync(emailDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while sending new order notification to admin");
                return Result<bool>.FailureResult("حدث خطأ أثناء إرسال إشعار الطلب الجديد للمدير");
            }
        }

        public async Task<Result<bool>> SendPaymentNotificationToAdminAsync(
            string orderNumber,
            string customerName,
            decimal amount,
            PaymentMethod method,
            string reference)
        {
            try
            {
                var owner = await GetOwnerRecipientAsync(OwnerNotificationKind.Payment);
                if (!owner.Enabled) return Result<bool>.SuccessResult(true);

                var safeReference = WebUtility.HtmlEncode(reference ?? string.Empty);
                var emailBody = $@"
                <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px; background-color: #f8f9fa;'>
                    <div style='background-color: white; padding: 30px; border-radius: 10px;'>
                        <h1 style='color: #7F22FF; text-align: center;'>دفع ناجح</h1>
                        <div style='background-color: #f8fafc; padding: 20px; border-radius: 8px;'>
                            <p><strong>رقم الطلب:</strong> <bdi dir='ltr'>{orderNumber}</bdi></p>
                            <p><strong>العميل:</strong> {customerName}</p>
                            <p><strong>المبلغ:</strong> {Money(amount)}</p>
                            <p><strong>طريقة الدفع:</strong> {GetPaymentMethodText(method)}</p>
                            <p><strong>المرجع:</strong> <bdi dir='ltr'>{safeReference}</bdi></p>
                            <p><strong>الوقت:</strong> {DateTime.UtcNow:yyyy-MM-dd HH:mm} UTC</p>
                        </div>
                    </div>
                </div>";

                return await SendEmailAsync(new EmailDto
                {
                    To = owner.Email,
                    Subject = $"دفع ناجح للطلب #{orderNumber} - قرطاج فيجن",
                    Body = emailBody,
                    IsHtml = true
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while sending payment notification to owner for {OrderNumber}", orderNumber);
                return Result<bool>.FailureResult("حدث خطأ أثناء إرسال إشعار الدفع للمالك");
            }
        }

        public async Task<Result<bool>> SendPaymentFailureNotificationToAdminAsync(
            string orderNumber,
            string customerName,
            string errorMessage)
        {
            try
            {
                var owner = await GetOwnerRecipientAsync(OwnerNotificationKind.Payment);
                if (!owner.Enabled) return Result<bool>.SuccessResult(true);

                var safeError = WebUtility.HtmlEncode(errorMessage ?? string.Empty);
                var emailBody = $@"
                <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px; background-color: #f8f9fa;'>
                    <div style='background-color: white; padding: 30px; border-radius: 10px;'>
                        <h1 style='color: #b91c1c; text-align: center;'>فشل في الدفع</h1>
                        <div style='background-color: #fef2f2; padding: 20px; border-radius: 8px;'>
                            <p><strong>رقم الطلب:</strong> <bdi dir='ltr'>{orderNumber}</bdi></p>
                            <p><strong>العميل:</strong> {customerName}</p>
                            <p><strong>السبب:</strong> {safeError}</p>
                            <p><strong>الوقت:</strong> {DateTime.UtcNow:yyyy-MM-dd HH:mm} UTC</p>
                        </div>
                    </div>
                </div>";

                return await SendEmailAsync(new EmailDto
                {
                    To = owner.Email,
                    Subject = $"فشل دفع الطلب #{orderNumber} - قرطاج فيجن",
                    Body = emailBody,
                    IsHtml = true
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while sending payment failure notification to owner for {OrderNumber}", orderNumber);
                return Result<bool>.FailureResult("حدث خطأ أثناء إرسال إشعار فشل الدفع للمالك");
            }
        }

        public async Task<Result<bool>> SendDirectTransferProofNotificationToAdminAsync(
            string orderNumber,
            string customerName,
            decimal amount)
        {
            try
            {
                var owner = await GetOwnerRecipientAsync(OwnerNotificationKind.Payment);
                if (!owner.Enabled) return Result<bool>.SuccessResult(true);

                var emailBody = $@"
                <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px; background-color: #f8f9fa;'>
                    <div style='background-color: white; padding: 30px; border-radius: 10px;'>
                        <h1 style='color: #7F22FF; text-align: center;'>إثبات تحويل جديد</h1>
                        <div style='background-color: #f8fafc; padding: 20px; border-radius: 8px;'>
                            <p><strong>رقم الطلب:</strong> <bdi dir='ltr'>{orderNumber}</bdi></p>
                            <p><strong>العميل:</strong> {customerName}</p>
                            <p><strong>المبلغ:</strong> {Money(amount)}</p>
                            <p><strong>الوقت:</strong> {DateTime.UtcNow:yyyy-MM-dd HH:mm} UTC</p>
                        </div>
                        <p>يرجى مراجعة الإثبات من لوحة التحكم.</p>
                    </div>
                </div>";

                return await SendEmailAsync(new EmailDto
                {
                    To = owner.Email,
                    Subject = $"إثبات تحويل جديد للطلب #{orderNumber} - قرطاج فيجن",
                    Body = emailBody,
                    IsHtml = true
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while sending direct transfer notification to owner for {OrderNumber}", orderNumber);
                return Result<bool>.FailureResult("حدث خطأ أثناء إرسال إشعار إثبات التحويل للمالك");
            }
        }

        public async Task<Result<bool>> SendPasswordChangedConfirmationEmailAsync(string email, string name)
        {
            try
            {
                var emailBody = $@"
                <div style='direction: rtl; font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px; background-color: #f8f9fa;'>
                    <div style='background-color: white; padding: 30px; border-radius: 10px; box-shadow: 0 2px 10px rgba(0,0,0,0.1);'>
                        <div style='text-align: center; margin-bottom: 30px;'>
                            <h1 style='color: #16a34a; margin-bottom: 10px;'>تم تغيير كلمة المرور</h1>
                            <p style='color: #64748b; font-size: 18px;'>مرحباً {name}</p>
                        </div>
                        
                        <div style='background-color: #f0fdf4; padding: 20px; border-radius: 8px; border-left: 4px solid #16a34a; margin-bottom: 20px;'>
                            <p style='margin: 0; color: #166534; font-weight: 500;'>تم تغيير كلمة المرور بنجاح</p>
                        </div>
                        
                        <div style='background-color: #f8fafc; padding: 20px; border-radius: 8px; margin-bottom: 20px;'>
                            <h3 style='color: #334155; margin-top: 0;'>تفاصيل التغيير:</h3>
                            <p><strong>تاريخ التغيير:</strong> {DateTime.Now:yyyy-MM-dd HH:mm}</p>
                        </div>
                        
                        <div style='background-color: #fffbeb; padding: 15px; border-radius: 6px; border-left: 4px solid #f59e0b; margin-bottom: 20px;'>
                            <p style='margin: 0; color: #92400e; font-size: 14px;'>
                                <strong>تنبيه أمني:</strong> إذا لم تقم بتغيير كلمة المرور، يرجى التواصل مع فريق الدعم فوراً.
                            </p>
                        </div>
                        
                        <div style='text-align: center; margin-top: 30px; padding-top: 20px; border-top: 1px solid #e2e8f0;'>
                            <p style='color: #64748b; font-size: 14px; margin: 0;'>فريق الأمان - قرطاج فيجن</p>
                        </div>
                    </div>
                </div>";

                var emailDto = new EmailDto
                {
                    To = email,
                    ToName = name,
                    Subject = "تأكيد تغيير كلمة المرور - قرطاج فيجن",
                    Body = emailBody,
                    IsHtml = true
                };

                return await SendEmailAsync(emailDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while sending password changed confirmation email to {Email}", email);
                return Result<bool>.FailureResult("حدث خطأ أثناء إرسال بريد تأكيد تغيير كلمة المرور");
            }
        }

        public async Task<Result<bool>> SendAccountActivationEmailAsync(string email, string name, string activationToken)
        {
            try
            {
                var activationUrl = $"{_configuration["AppSettings:BaseUrl"]}/activate-account?token={activationToken}";
                
                var emailBody = $@"
                <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px; background-color: #f8f9fa;'>
                    <div style='background-color: white; padding: 30px; border-radius: 10px; box-shadow: 0 2px 10px rgba(0,0,0,0.1);'>
                        <div style='text-align: center; margin-bottom: 30px;'>
                            <h1 style='color: #16a34a; margin-bottom: 10px;'>تفعيل الحساب</h1>
                            <p style='color: #64748b; font-size: 18px;'>مرحباً {name}</p>
                        </div>
                        
                        <div style='background-color: #f0fdf4; padding: 20px; border-radius: 8px; border-left: 4px solid #16a34a; margin-bottom: 20px;'>
                            <p style='margin: 0; color: #166534; font-weight: 500;'>يرجى تفعيل حسابك لإكمال التسجيل</p>
                        </div>
                        
                        <p style='line-height: 1.6; color: #475569; margin-bottom: 20px;'>
                            شكراً لتسجيلك في قرطاج فيجن. لإكمال عملية التسجيل وتفعيل حسابك، يرجى النقر على الرابط أدناه:
                        </p>
                        
                        <div style='text-align: center; margin: 30px 0;'>
                            <a href='{activationUrl}' style='background-color: #16a34a; color: white; padding: 12px 30px; text-decoration: none; border-radius: 6px; font-weight: 500;'>تفعيل الحساب</a>
                        </div>
                        
                        <div style='background-color: #fffbeb; padding: 15px; border-radius: 6px; border-left: 4px solid #f59e0b; margin-bottom: 20px;'>
                            <p style='margin: 0; color: #92400e; font-size: 14px;'>
                                <strong>ملاحظة:</strong> هذا الرابط صالح لمدة 24 ساعة فقط.
                            </p>
                        </div>
                        
                        <div style='text-align: center; margin-top: 30px; padding-top: 20px; border-top: 1px solid #e2e8f0;'>
                            <p style='color: #64748b; font-size: 14px; margin: 0;'>فريق قرطاج فيجن</p>
                        </div>
                    </div>
                </div>";

                var emailDto = new EmailDto
                {
                    To = email,
                    ToName = name,
                    Subject = "تفعيل الحساب - قرطاج فيجن",
                    Body = emailBody,
                    IsHtml = true
                };

                return await SendEmailAsync(emailDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while sending account activation email to {Email}", email);
                return Result<bool>.FailureResult("حدث خطأ أثناء إرسال بريد تفعيل الحساب");
            }
        }

        private static string GetOrderStatusText(OrderStatus status)
        {
            return status switch
            {
                OrderStatus.Pending => "في الانتظار",
                OrderStatus.Processing => "قيد المعالجة",
                OrderStatus.Shipped => "تم الشحن",
                OrderStatus.Delivered => "تم التسليم",
                OrderStatus.Cancelled => "ملغي",
                _ => "غير محدد"
            };
        }

        private static string GetOrderStatusColor(OrderStatus status)
        {
            return status switch
            {
                OrderStatus.Pending => "#fffbeb",
                OrderStatus.Processing => "#f0f9ff",
                OrderStatus.Shipped => "#f0fdf4",
                OrderStatus.Delivered => "#f0fdf4",
                OrderStatus.Cancelled => "#fef2f2",
                _ => "#f8fafc"
            };
        }

        private static string GetPaymentMethodText(PaymentMethod method)
        {
            return method switch
            {
                PaymentMethod.DirectTransfer => "تحويل مباشر",
                PaymentMethod.AmwalPay => "AmwalPay",
                PaymentMethod.CashOnDelivery => "الدفع عند الاستلام",
                _ => "غير محدد"
            };
        }
    }
}