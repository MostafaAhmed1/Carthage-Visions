using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using ECommerceApp.Application.Dtos;
using ECommerceApp.Application.Dtos.AmwalPay;
using ECommerceApp.Application.Interfaces;
using ECommerceApp.Application.Settings;
using ECommerceApp.Domain.Entities;
using ECommerceApp.Domain.Enums;
using ECommerceApp.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace ECommerceApp.Infrastructure.Services;

public class AmwalPayService : IAmwalPayService
{
    private static readonly string[] CallbackHashFields =
    {
        "amount", "currencyId", "customerId", "customerTokenId", "merchantId",
        "merchantReference", "responseCode", "terminalId", "transactionId", "transactionTime"
    };

    private static readonly string[] CloudHashFields =
    {
        "Amount", "AuthorizationDateTime", "CurrencyId", "DateTimeLocalTrxn", "MerchantId",
        "MerchantReference", "Message", "PaidThrough", "ResponseCode", "SystemReference",
        "TerminalId", "TxnType"
    };

    private readonly HttpClient _httpClient;
    private readonly IStorePaymentSettingsService _storePaymentSettings;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmailService _emailService;
    private readonly ILogger<AmwalPayService> _logger;

    public AmwalPayService(
        HttpClient httpClient,
        IStorePaymentSettingsService storePaymentSettings,
        IUnitOfWork unitOfWork,
        IEmailService emailService,
        ILogger<AmwalPayService> logger)
    {
        _httpClient = httpClient;
        _storePaymentSettings = storePaymentSettings;
        _unitOfWork = unitOfWork;
        _emailService = emailService;
        _logger = logger;
    }

    public async Task<AmwalCheckoutSession> CreateCheckoutSessionAsync(
        Guid orderId,
        decimal amount,
        string description,
        string? customerId)
    {
        var settings = await _storePaymentSettings.GetLiveSettingsAsync();
        EnsureCredentials(settings);

        var merchantReference = Guid.NewGuid().ToString("N");
        var requestDateTime = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fff'Z'", CultureInfo.InvariantCulture);
        var returnUrl = AppendQuery(settings.ReturnUrl, "merchantReference", merchantReference);
        returnUrl = AppendQuery(returnUrl, "tranRef", orderId.ToString());

        var request = new AmwalInitializePaymentRequest
        {
            MerchantId = int.Parse(settings.MerchantId, CultureInfo.InvariantCulture),
            TerminalId = int.Parse(settings.TerminalId, CultureInfo.InvariantCulture),
            Amount = amount,
            Currency = settings.CurrencyId,
            Language = settings.EffectiveLanguage,
            MerchantReference = merchantReference,
            RequestDateTime = requestDateTime,
            ReturnUrl = returnUrl,
            CancelUrl = AppendQuery(settings.CancelUrl, "merchantReference", merchantReference),
            PaymentViewType = settings.PaymentViewType,
            MerchantCustomerId = string.IsNullOrWhiteSpace(customerId) ? null : customerId,
            OrderItems = null,
            AskForContactInformationFieldsType = 4,
            Udf = JsonSerializer.Serialize(new { v1 = orderId.ToString(), v2 = "carthage-visions" }),
            PrimaryColor = settings.PrimaryColor
        };

        var hashFields = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["amount"] = FormatDecimal(request.Amount),
            ["currency"] = request.Currency.ToString(CultureInfo.InvariantCulture),
            ["language"] = request.Language.ToString(CultureInfo.InvariantCulture),
            ["merchantId"] = request.MerchantId.ToString(CultureInfo.InvariantCulture),
            ["merchantReference"] = request.MerchantReference,
            ["requestDateTime"] = request.RequestDateTime,
            ["returnUrl"] = request.ReturnUrl,
            ["terminalId"] = request.TerminalId.ToString(CultureInfo.InvariantCulture)
        };

        if (!string.IsNullOrWhiteSpace(request.CancelUrl))
            hashFields["cancelUrl"] = request.CancelUrl;
        if (!string.IsNullOrWhiteSpace(request.PrimaryColor))
            hashFields["primaryColor"] = request.PrimaryColor;
        if (!string.IsNullOrWhiteSpace(request.Udf))
            hashFields["udf"] = request.Udf;
        if (!string.IsNullOrWhiteSpace(request.MerchantCustomerId))
            hashFields["merchantCustomerId"] = request.MerchantCustomerId;

        request.SecureHashValue = ComputeHash(hashFields, settings);

        var response = await InitializePaymentAsync(request);
        if (!response.Success || !string.Equals(response.ResponseCode, "00") || string.IsNullOrWhiteSpace(response.Data))
        {
            var detail = string.Join("; ", response.ErrorList ?? new List<string>());
            throw new ApplicationException($"AmwalPay initialization rejected: {response.Message} {detail}".Trim());
        }

        var existing = await _unitOfWork.Payments.GetFirstOrDefaultAsync(p => p.TransactionId == merchantReference);
        if (existing == null)
        {
            await _unitOfWork.Payments.AddAsync(new Payment
            {
                Id = Guid.NewGuid(),
                OrderId = orderId,
                TransactionId = merchantReference,
                Amount = amount,
                Status = PaymentStatus.Pending,
                Method = PaymentMethod.AmwalPay,
                Currency = "OMR",
                CreatedAt = DateTime.UtcNow
            });
            await _unitOfWork.SaveChangesAsync();
        }

        return new AmwalCheckoutSession
        {
            RedirectUrl = response.Data,
            MerchantReference = merchantReference,
            CheckoutScriptUrl = settings.CheckoutScriptUrl
        };
    }

    public async Task<AmwalInitializePaymentResponse> InitializePaymentAsync(AmwalInitializePaymentRequest request)
    {
        var settings = await _storePaymentSettings.GetLiveSettingsAsync();
        var url = $"{settings.EffectiveBaseUrl}{settings.InitializePaymentPath}";
        var json = JsonSerializer.Serialize(request);
        using var content = new StringContent(json, Encoding.UTF8, "application/json");
        using var response = await _httpClient.PostAsync(url, content);
        var payload = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogError("AmwalPay InitializePayment failed with {StatusCode}: {Payload}", response.StatusCode, payload);
            throw new ApplicationException($"AmwalPay InitializePayment failed: {payload}");
        }

        var result = JsonSerializer.Deserialize<AmwalInitializePaymentResponse>(payload)
                     ?? throw new ApplicationException("AmwalPay InitializePayment returned an empty response.");
        return result;
    }

    public bool ValidateSignature(AmwalNotificationSource source, IReadOnlyDictionary<string, string> fields)
    {
        var received = FindField(fields, source == AmwalNotificationSource.CloudNotification ? "SecureHash" : "secureHashValue");
        if (string.IsNullOrWhiteSpace(received))
            return false;

        var names = source == AmwalNotificationSource.CloudNotification ? CloudHashFields : CallbackHashFields;
        var canonical = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var name in names)
        {
            var value = FindField(fields, name);
            if (!string.IsNullOrWhiteSpace(value))
                canonical[name] = value;
        }

        if (canonical.Count < 5)
            return false;

        var settings = _storePaymentSettings.ResolveLiveSettings();
        var expected = ComputeHash(canonical, settings);
        if (received.Length != expected.Length)
            return false;

        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(received.ToUpperInvariant()),
            Encoding.UTF8.GetBytes(expected));
    }

    public async Task<AmwalNotificationResult> ProcessNotificationAsync(
        AmwalNotificationSource source,
        IReadOnlyDictionary<string, string> fields)
    {
        if (!ValidateSignature(source, fields))
            throw new ApplicationException("AmwalPay notification signature is invalid.");

        var merchantReference = FindField(fields, "merchantReference")
                                ?? throw new ApplicationException("AmwalPay notification has no merchant reference.");
        var payment = await _unitOfWork.Payments.GetFirstOrDefaultAsync(p => p.TransactionId == merchantReference);
        if (payment == null)
            throw new ApplicationException($"No local payment found for merchant reference {merchantReference}.");

        var settings = _storePaymentSettings.ResolveLiveSettings();
        var merchantId = FindField(fields, "merchantId");
        var terminalId = FindField(fields, "terminalId");
        if (!string.Equals(merchantId, settings.MerchantId) || !string.Equals(terminalId, settings.TerminalId))
            throw new ApplicationException("AmwalPay notification merchant or terminal does not match configuration.");

        var amountField = FindField(fields, "amount");
        if (decimal.TryParse(amountField, NumberStyles.Any, CultureInfo.InvariantCulture, out var amount) &&
            Math.Abs(amount - payment.Amount) > 0.001m)
            throw new ApplicationException("AmwalPay notification amount does not match the local payment.");

        var responseCode = FindField(fields, "responseCode") ?? string.Empty;
        var message = FindField(fields, "message") ?? string.Empty;
        var transactionId = FindField(fields, "transactionId") ?? FindField(fields, "SystemReference") ?? string.Empty;
        var isSuccessFlag = FindField(fields, "isSuccess");
        var success = responseCode == "00" &&
                      (isSuccessFlag == null || bool.TryParse(isSuccessFlag, out var flag) && flag);

        var previousStatus = payment.Status;
        payment.Status = success ? PaymentStatus.Completed : PaymentStatus.Failed;
        payment.ProviderReference = string.IsNullOrWhiteSpace(transactionId) ? payment.ProviderReference : transactionId;
        payment.ErrorMessage = success ? null : Truncate(string.IsNullOrWhiteSpace(message) ? "AmwalPay payment failed" : message);
        payment.ProcessedAt = ParseAmwalDate(FindField(fields, "transactionTime") ?? FindField(fields, "DateTimeLocalTrxn")) ?? DateTime.UtcNow;
        payment.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.Payments.UpdateAsync(payment);

        Order? order = null;
        if (payment.OrderId.HasValue)
        {
            order = await _unitOfWork.Orders.GetByIdAsync(payment.OrderId.Value);
            if (order != null)
            {
                order.Status = success ? OrderStatus.Processing : OrderStatus.PaymentFailed;
                order.UpdatedAt = DateTime.UtcNow;
                await _unitOfWork.Orders.UpdateAsync(order);
            }
        }

        await _unitOfWork.SaveChangesAsync();
        _logger.LogInformation("AmwalPay {Source} processed for {MerchantReference}: {Status}", source, merchantReference, payment.Status);

        if (previousStatus != payment.Status)
            await NotifyPaymentOutcomeAsync(payment, order, success);

        return new AmwalNotificationResult
        {
            Success = success,
            MerchantReference = merchantReference,
            TransactionId = payment.ProviderReference ?? transactionId,
            Message = message,
            Amount = payment.Amount,
            ProcessedAt = payment.ProcessedAt
        };
    }

    public async Task<PaymentDto?> RefreshPaymentAsync(string merchantReference)
    {
        var settings = await _storePaymentSettings.GetLiveSettingsAsync();
        EnsureCredentials(settings);

        var payment = await _unitOfWork.Payments.GetFirstOrDefaultAsync(p => p.TransactionId == merchantReference);
        if (payment == null)
            return null;

        var requestDateTime = DateTime.UtcNow.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);
        var hashFields = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["merchantId"] = settings.MerchantId,
            ["merchantReference"] = merchantReference,
            ["requestDateTime"] = requestDateTime
        };

        var body = new
        {
            merchantId = int.Parse(settings.MerchantId, CultureInfo.InvariantCulture),
            merchantReference,
            requestDateTime,
            secureHashValue = ComputeHash(hashFields, settings)
        };

        var url = $"{settings.EffectiveBaseUrl}{settings.VerificationPath}";
        var json = JsonSerializer.Serialize(body);
        using var content = new StringContent(json, Encoding.UTF8, "application/json");
        using var response = await _httpClient.PostAsync(url, content);
        var payload = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            throw new ApplicationException($"AmwalPay verification failed: {payload}");

        var result = JsonSerializer.Deserialize<AmwalTransactionLookupResponse>(payload);
        if (result == null || !result.Success)
            throw new ApplicationException($"AmwalPay verification rejected: {result?.Message}");

        var approved = result.Data?.FirstOrDefault(t => t.ResponseCode == "00");
        if (approved != null && payment.Status != PaymentStatus.Completed)
        {
            var previousStatus = payment.Status;
            payment.Status = PaymentStatus.Completed;
            payment.ProviderReference = approved.Id ?? payment.ProviderReference;
            payment.ProcessedAt = approved.TransactionDateTime ?? DateTime.UtcNow;
            payment.ErrorMessage = null;
            payment.UpdatedAt = DateTime.UtcNow;
            await _unitOfWork.Payments.UpdateAsync(payment);

            Order? order = null;
            if (payment.OrderId.HasValue)
            {
                order = await _unitOfWork.Orders.GetByIdAsync(payment.OrderId.Value);
                if (order != null)
                {
                    order.Status = OrderStatus.Processing;
                    order.UpdatedAt = DateTime.UtcNow;
                    await _unitOfWork.Orders.UpdateAsync(order);
                }
            }

            await _unitOfWork.SaveChangesAsync();

            if (previousStatus != payment.Status)
                await NotifyPaymentOutcomeAsync(payment, order, success: true);
        }

        return MapToDto(payment);
    }

    public Task RefundPaymentAsync(string merchantReference, decimal amount)
    {
        throw new NotSupportedException(
            "AmwalPay refunds must be processed in the merchant portal until a refund webhook API is enabled for this merchant.");
    }

    private async Task NotifyPaymentOutcomeAsync(Payment payment, Order? order, bool success)
    {
        try
        {
            var orderNumber = order?.OrderNumber ?? payment.OrderId?.ToString() ?? payment.TransactionId;
            var customer = order != null
                ? await _unitOfWork.Users.GetByIdAsync(order.UserId)
                : null;
            var customerName = string.IsNullOrWhiteSpace(customer?.FirstName)
                ? "العميل"
                : customer!.FirstName;

            if (success)
            {
                if (!string.IsNullOrWhiteSpace(customer?.Email))
                {
                    await _emailService.SendPaymentConfirmationEmailAsync(
                        customer.Email, customerName, orderNumber, payment.Amount, PaymentMethod.AmwalPay);
                }

                await _emailService.SendPaymentNotificationToAdminAsync(
                    orderNumber, customerName, payment.Amount, PaymentMethod.AmwalPay,
                    payment.ProviderReference ?? payment.TransactionId);
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(customer?.Email))
                {
                    await _emailService.SendPaymentFailedEmailAsync(
                        customer.Email, customerName, orderNumber, payment.ErrorMessage ?? string.Empty);
                }

                await _emailService.SendPaymentFailureNotificationToAdminAsync(
                    orderNumber, customerName, payment.ErrorMessage ?? string.Empty);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Payment notification failed for {MerchantReference}", payment.TransactionId);
        }
    }

    private static void EnsureCredentials(AmwalPayLiveSettings settings)
    {
        if (!int.TryParse(settings.MerchantId, NumberStyles.Integer, CultureInfo.InvariantCulture, out _) ||
            !int.TryParse(settings.TerminalId, NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
            throw new ApplicationException("AmwalPay merchant/terminal id is not configured.");

        if (string.IsNullOrWhiteSpace(settings.SecureHashKey))
            throw new ApplicationException("AmwalPay secure hash key is not configured.");

        if (string.IsNullOrWhiteSpace(settings.EffectiveBaseUrl))
            throw new ApplicationException("AmwalPay webhook base URL is not configured.");
    }

    private static string ComputeHash(IReadOnlyDictionary<string, string> fields, AmwalPayLiveSettings settings)
    {
        var payload = string.Join("&", fields
            .Where(pair => !string.IsNullOrWhiteSpace(pair.Value))
            .OrderBy(pair => pair.Key, StringComparer.Ordinal)
            .Select(pair => $"{pair.Key}={pair.Value}"));

        var key = Convert.FromHexString(settings.SecureHashKey.Trim());
        using var hmac = new HMACSHA256(key);
        var digest = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
        return Convert.ToHexString(digest);
    }

    private static string? FindField(IReadOnlyDictionary<string, string> fields, string name)
    {
        if (fields.TryGetValue(name, out var value))
            return value;

        var match = fields.FirstOrDefault(pair => string.Equals(pair.Key, name, StringComparison.OrdinalIgnoreCase));
        return match.Value;
    }

    private static string FormatDecimal(decimal value) => value.ToString("0.###", CultureInfo.InvariantCulture);

    private static string AppendQuery(string url, string key, string value)
    {
        if (string.IsNullOrWhiteSpace(url))
            return url;

        var separator = url.Contains('?') ? '&' : '?';
        return $"{url}{separator}{key}={Uri.EscapeDataString(value)}";
    }

    private static DateTime? ParseAmwalDate(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        string[] formats =
        {
            "yyyyMMddHHmmss",
            "yyyy-MM-ddTHH:mm:ss.fffffffZ",
            "yyyy-MM-ddTHH:mm:ss.fffZ",
            "yyyy-MM-ddTHH:mm:ssZ",
            "dd/MM/yyyy, h:mm:ss tt"
        };

        return DateTime.TryParseExact(value, formats, CultureInfo.InvariantCulture,
            DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var parsed)
            ? parsed
            : null;
    }

    private static string Truncate(string value) => value.Length <= 500 ? value : value[..500];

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
}
