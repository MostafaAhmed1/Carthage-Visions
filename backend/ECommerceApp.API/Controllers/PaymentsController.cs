using System.Text;
using System.Text.Json;
using ECommerceApp.Application.Common;
using ECommerceApp.Application.Dtos;
using ECommerceApp.Application.Dtos.AmwalPay;
using ECommerceApp.Application.Interfaces;
using ECommerceApp.Domain.Entities;
using ECommerceApp.Domain.Enums;
using ECommerceApp.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly IAmwalPayService _amwalPayService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<PaymentsController> _logger;
    private readonly string _websiteBaseUrl;

    public PaymentsController(
        IAmwalPayService amwalPayService,
        IUnitOfWork unitOfWork,
        ILogger<PaymentsController> logger,
        IConfiguration configuration)
    {
        _amwalPayService = amwalPayService;
        _unitOfWork = unitOfWork;
        _logger = logger;
        _websiteBaseUrl = configuration["WebsiteBaseUrl"]?.TrimEnd('/') ?? "http://localhost:5173";
    }

    [HttpPost("request")]
    public async Task<IActionResult> CreatePayment([FromBody] PaymentRequest request)
    {
        if (!Guid.TryParse(request.CartId, out var orderId))
            return BadRequest(new { message = "معرف الطلب غير صالح" });

        var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
        if (order == null)
            return NotFound(new { message = "الطلب غير موجود" });

        if (order.Status == OrderStatus.Cancelled)
            return BadRequest(new { message = "لا يمكن الدفع لطلب ملغي" });

        if (order.Status != OrderStatus.Pending && order.Status != OrderStatus.PaymentFailed)
            return BadRequest(new { message = "لا يمكن الدفع لهذا الطلب في حالته الحالية" });

        var completedPayment = await _unitOfWork.Payments.GetFirstOrDefaultAsync(p =>
            p.OrderId == orderId && p.Status == PaymentStatus.Completed);
        if (completedPayment != null)
            return BadRequest(new { message = "تم دفع هذا الطلب بالفعل" });

        // The server is authoritative for the amount; the client value is never trusted.
        var session = await _amwalPayService.CreateCheckoutSessionAsync(
            orderId,
            order.TotalAmount,
            string.IsNullOrWhiteSpace(request.Description) ? $"Order {order.OrderNumber ?? orderId.ToString()}" : request.Description,
            order.UserId.ToString());

        return Ok(new { redirectUrl = session.RedirectUrl, merchantReference = session.MerchantReference });
    }

    [HttpPost("callback")]
    [AllowAnonymous]
    public async Task<IActionResult> Callback()
    {
        return await ProcessNotificationAsync(AmwalNotificationSource.Callback);
    }

    [HttpPost("cloud-notification")]
    [AllowAnonymous]
    public async Task<IActionResult> CloudNotification()
    {
        return await ProcessNotificationAsync(AmwalNotificationSource.CloudNotification);
    }

    [HttpGet("return")]
    [HttpPost("return")]
    [AllowAnonymous]
    public async Task<IActionResult> Return()
    {
        var fields = await ReadFieldsAsync();
        var merchantReference = FindField(fields, "merchantReference") ?? FindField(fields, "tranRef") ?? string.Empty;

        try
        {
            if (!string.IsNullOrWhiteSpace(merchantReference))
                await _amwalPayService.ProcessNotificationAsync(AmwalNotificationSource.Return, fields);

            return Redirect($"{_websiteBaseUrl}/payment-result?tranRef={Uri.EscapeDataString(merchantReference)}");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "AmwalPay return verification failed for {MerchantReference}", merchantReference);
            var message = Uri.EscapeDataString(ex.Message);
            return Redirect($"{_websiteBaseUrl}/payment-result?tranRef={Uri.EscapeDataString(merchantReference)}&paymentError={message}");
        }
    }

    private async Task<IActionResult> ProcessNotificationAsync(AmwalNotificationSource source)
    {
        try
        {
            var fields = await ReadFieldsAsync();
            var result = await _amwalPayService.ProcessNotificationAsync(source, fields);

            return source == AmwalNotificationSource.CloudNotification
                ? Ok(new { message = "success", success = true })
                : Ok(new { success = true, merchantReference = result.MerchantReference, status = result.Success });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing AmwalPay {Source}", source);
            return StatusCode(400, new { success = false, message = ex.Message });
        }
    }

    [HttpPost("verify/{transactionRef}")]
    [Authorize]
    public async Task<IActionResult> VerifyPayment(string transactionRef)
    {
        try
        {
            var payment = await FindPaymentWithRetryAsync(transactionRef, maxAttempts: 3, delayMs: 600);
            var reference = payment?.TransactionId ?? transactionRef;

            if (Guid.TryParse(reference, out _) && payment == null)
                return Ok(Result<PaymentDto>.FailureResult("لم يتم العثور على حالة الدفع بعد، يرجى المحاولة مرة أخرى خلال ثوانٍ."));

            try
            {
                var refreshed = await _amwalPayService.RefreshPaymentAsync(reference);
                if (refreshed != null)
                    return Ok(Result<PaymentDto>.SuccessResult(refreshed));
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Live AmwalPay verification unavailable for {Reference}; using stored state", reference);
            }

            if (payment != null)
                return Ok(Result<PaymentDto>.SuccessResult(MapToDto(payment)));

            return Ok(Result<PaymentDto>.FailureResult("لم يتم العثور على حالة الدفع بعد، يرجى المحاولة مرة أخرى خلال ثوانٍ."));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error verifying payment: {TransactionRef}", transactionRef);
            return StatusCode(500, Result<PaymentDto>.FailureResult("فشل في التحقق من الدفع"));
        }
    }

    private async Task<Payment?> FindPaymentWithRetryAsync(string reference, int maxAttempts, int delayMs)
    {
        for (var attempt = 1; attempt <= maxAttempts; attempt++)
        {
            var payment = await FindPaymentAsync(reference);
            if (payment != null)
                return payment;

            if (attempt < maxAttempts)
                await Task.Delay(delayMs);
        }

        return null;
    }

    private async Task<Payment?> FindPaymentAsync(string reference)
    {
        if (Guid.TryParse(reference, out var orderId))
        {
            var payments = await _unitOfWork.Payments.GetAllAsync(p =>
                p.OrderId == orderId && p.Method == PaymentMethod.AmwalPay);

            return payments
                .OrderByDescending(p => p.Status == PaymentStatus.Completed)
                .ThenByDescending(p => p.ProcessedAt ?? DateTime.MinValue)
                .ThenByDescending(p => p.CreatedAt)
                .FirstOrDefault();
        }

        return await _unitOfWork.Payments.GetFirstOrDefaultAsync(p => p.TransactionId == reference);
    }

    private static PaymentDto MapToDto(Payment payment) => new()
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

    [HttpPost("refund/{transactionRef}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> RefundPayment(string transactionRef, [FromBody] decimal amount)
    {
        try
        {
            await _amwalPayService.RefundPaymentAsync(transactionRef, amount);
            return Ok(new { success = true });
        }
        catch (NotSupportedException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing refund: {TransactionRef}", transactionRef);
            return StatusCode(500, new { message = "فشل في معالجة الاسترداد" });
        }
    }

    [HttpGet("user/{userId}")]
    [Authorize]
    public async Task<IActionResult> GetUserPayments(Guid userId)
    {
        var payments = await _unitOfWork.Payments.GetAllAsync(p =>
            p.Order != null && p.Order.UserId == userId);

        return Ok(Result<List<PaymentDto>>.SuccessResult(payments.Select(MapToDto).ToList()));
    }

    private async Task<Dictionary<string, string>> ReadFieldsAsync()
    {
        var fields = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        foreach (var pair in Request.Query)
            fields[pair.Key] = pair.Value.FirstOrDefault() ?? string.Empty;

        if (Request.HasFormContentType)
        {
            foreach (var pair in Request.Form)
                fields[pair.Key] = pair.Value.FirstOrDefault() ?? string.Empty;
        }

        Request.EnableBuffering();
        using (var reader = new StreamReader(Request.Body, Encoding.UTF8, leaveOpen: true))
        {
            var raw = await reader.ReadToEndAsync();
            Request.Body.Position = 0;

            if (!string.IsNullOrWhiteSpace(raw) && raw.TrimStart().StartsWith('{'))
            {
                using var document = JsonDocument.Parse(raw);
                foreach (var property in document.RootElement.EnumerateObject())
                    fields[property.Name] = property.Value.ValueKind switch
                    {
                        JsonValueKind.String => property.Value.GetString() ?? string.Empty,
                        JsonValueKind.Number => property.Value.GetRawText(),
                        JsonValueKind.True => "true",
                        JsonValueKind.False => "false",
                        JsonValueKind.Null => string.Empty,
                        _ => property.Value.GetRawText()
                    };
            }
        }

        foreach (var header in new[] { "Signature", "SecureHash", "secureHashValue" })
        {
            var value = Request.Headers[header].FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(value))
                fields[header] = value;
        }

        return fields;
    }

    private static string? FindField(IReadOnlyDictionary<string, string> fields, string name)
    {
        if (fields.TryGetValue(name, out var value) && !string.IsNullOrWhiteSpace(value))
            return value;

        var match = fields.FirstOrDefault(pair =>
            string.Equals(pair.Key, name, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(pair.Value));
        return match.Value;
    }
}
