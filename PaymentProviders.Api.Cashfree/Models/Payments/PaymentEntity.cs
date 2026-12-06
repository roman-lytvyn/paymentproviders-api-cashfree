using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class PaymentEntity
{
    /// <summary>Payment entity full object.</summary>
    [JsonProperty("cf_payment_id")]
    public string? CfPaymentId { get; set; }

    [JsonProperty("order_id")]
    public string? OrderId { get; set; }

    [JsonProperty("entity")]
    public string? Entity { get; set; }

    /// <summary>The error details are present only for failed payments.</summary>
    [JsonProperty("error_details")]
    public ErrorDetailsInPaymentsEntity? ErrorDetails { get; set; }

    [JsonProperty("is_captured")]
    public bool? IsCaptured { get; set; }

    /// <summary>Order amount can be different from payment amount if you collect service fee from the customer.</summary>
    [JsonProperty("order_amount")]
    public decimal? OrderAmount { get; set; }

    /// <summary>Type of payment group. One of ['prepaid_card', 'upi_ppi_offline', 'cash', 'upi_credit_card', 'paypal', 'net_banking', 'cardless_emi', 'credit_card', 'bank_transfer', 'pay_later', 'debit_card_emi', 'debit_card', 'wallet', 'upi_ppi', 'upi', 'credit_card_emi', 'upi_credit_line'].</summary>
    [JsonProperty("payment_group")]
    public string? PaymentGroup { get; set; }

    [JsonProperty("payment_currency")]
    public string? PaymentCurrency { get; set; }

    [JsonProperty("payment_amount")]
    public decimal? PaymentAmount { get; set; }

    /// <summary>This is the time when the payment was initiated.</summary>
    [JsonProperty("payment_time")]
    public string? PaymentTime { get; set; }

    /// <summary>This is the time when the payment reaches its terminal state.</summary>
    [JsonProperty("payment_completion_time")]
    public string? PaymentCompletionTime { get; set; }

    /// <summary>The transaction status can be one of ["SUCCESS", "NOT_ATTEMPTED", "FAILED", "USER_DROPPED", "VOID", "CANCELLED", "PENDING"].</summary>
    /// <seealso cref="PaymentEntityPaymentStatus"/>
    [JsonProperty("payment_status")]
    public string? PaymentStatus { get; set; }

    [JsonProperty("payment_message")]
    public string? PaymentMessage { get; set; }

    /// <summary>Issuing bank’s transaction reference number.</summary>
    [JsonProperty("bank_reference")]
    public string? BankReference { get; set; }

    /// <summary>Authorisation ID provided by the issuing bank.</summary>
    [JsonProperty("auth_id")]
    public string? AuthId { get; set; }

    [JsonProperty("order_currency")]
    public string? OrderCurrency { get; set; }

    /// <summary>If preauth enabled for account you will get this body.</summary>
    [JsonProperty("authorization")]
    public AuthorizationInPaymentsEntity? Authorization { get; set; }

    [JsonProperty("payment_method")]
    public PaymentEntityPaymentMethod? PaymentMethod { get; set; }

    /// <summary>International payment details.</summary>
    [JsonProperty("international_payment")]
    public InternationalPaymentEntity? InternationalPayment { get; set; }

    /// <summary>payment gateway details present in the webhook response.</summary>
    [JsonProperty("payment_gateway_details")]
    public PaymentGatewayDetails? PaymentGatewayDetails { get; set; }

    [JsonProperty("payment_surcharge")]
    public PaymentEntityPaymentSurcharge? PaymentSurcharge { get; set; }
}
