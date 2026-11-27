using System.Text.Json.Serialization;

namespace ECommerceApp.Application.Dtos.AmwalPay;

public enum AmwalNotificationSource
{
    Return,
    Callback,
    CloudNotification
}

public class AmwalInitializePaymentRequest
{
    [JsonPropertyName("merchantId")]
    public int MerchantId { get; set; }

    [JsonPropertyName("terminalId")]
    public int TerminalId { get; set; }

    [JsonPropertyName("amount")]
    public decimal Amount { get; set; }

    [JsonPropertyName("currency")]
    public int Currency { get; set; }

    [JsonPropertyName("language")]
    public int Language { get; set; }

    [JsonPropertyName("merchantReference")]
    public string MerchantReference { get; set; } = string.Empty;

    [JsonPropertyName("requestDateTime")]
    public string RequestDateTime { get; set; } = string.Empty;

    [JsonPropertyName("returnUrl")]
    public string ReturnUrl { get; set; } = string.Empty;

    [JsonPropertyName("cancelUrl")]
    public string CancelUrl { get; set; } = string.Empty;

    [JsonPropertyName("returnUrlMethodType")]
    public string ReturnUrlMethodType { get; set; } = "Get";

    [JsonPropertyName("paymentViewType")]
    public int PaymentViewType { get; set; } = 2;

    [JsonPropertyName("merchantCustomerId")]
    public string? MerchantCustomerId { get; set; }

    [JsonPropertyName("orderItems")]
    public string? OrderItems { get; set; }

    [JsonPropertyName("askForContactInformationFieldsType")]
    public int AskForContactInformationFieldsType { get; set; } = 4;

    [JsonPropertyName("udf")]
    public string? Udf { get; set; }

    [JsonPropertyName("primaryColor")]
    public string? PrimaryColor { get; set; }

    [JsonPropertyName("secureHashValue")]
    public string SecureHashValue { get; set; } = string.Empty;
}

public class AmwalInitializePaymentResponse
{
    [JsonPropertyName("success")]
    public bool Success { get; set; }

    [JsonPropertyName("responseCode")]
    public string? ResponseCode { get; set; }

    [JsonPropertyName("message")]
    public string? Message { get; set; }

    [JsonPropertyName("data")]
    public string? Data { get; set; }

    [JsonPropertyName("errorList")]
    public List<string>? ErrorList { get; set; }
}

public class AmwalTransactionLookupResponse
{
    [JsonPropertyName("success")]
    public bool Success { get; set; }

    [JsonPropertyName("responseCode")]
    public string? ResponseCode { get; set; }

    [JsonPropertyName("message")]
    public string? Message { get; set; }

    [JsonPropertyName("data")]
    public List<AmwalTransaction>? Data { get; set; }

    [JsonPropertyName("errorList")]
    public List<string>? ErrorList { get; set; }
}

public class AmwalTransaction
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("merchantReference")]
    public string? MerchantReference { get; set; }

    [JsonPropertyName("amount")]
    public decimal Amount { get; set; }

    [JsonPropertyName("currencyId")]
    public int CurrencyId { get; set; }

    [JsonPropertyName("responseCode")]
    public string? ResponseCode { get; set; }

    [JsonPropertyName("responseCodeName")]
    public string? ResponseCodeName { get; set; }

    [JsonPropertyName("transactionDateTime")]
    public DateTime? TransactionDateTime { get; set; }
}

public sealed class AmwalNotificationResult
{
    public bool Success { get; init; }
    public string MerchantReference { get; init; } = string.Empty;
    public string TransactionId { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public DateTime? ProcessedAt { get; init; }
}

public sealed class AmwalCheckoutSession
{
    public string RedirectUrl { get; init; } = string.Empty;
    public string MerchantReference { get; init; } = string.Empty;

    /// <summary>Checkout script URL resolved from live owner settings.</summary>
    public string CheckoutScriptUrl { get; init; } = string.Empty;
}
