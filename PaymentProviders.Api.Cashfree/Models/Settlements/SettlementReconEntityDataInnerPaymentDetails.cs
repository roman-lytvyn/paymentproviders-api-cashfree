using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class SettlementReconEntityDataInnerPaymentDetails
{
    /// <summary>Payment amount captured.</summary>
    [JsonProperty("payment_amount")]
    public decimal? PaymentAmount { get; set; }

    /// <summary>Payment Currency type - INR.</summary>
    [JsonProperty("payment_currency")]
    public string? PaymentCurrency { get; set; }

    /// <summary>Unique transaction reference number of the payment.</summary>
    [JsonProperty("bank_reference")]
    public string? BankReference { get; set; }

    /// <summary>Date and time when the payment was initiated.</summary>
    [JsonProperty("payment_time")]
    public string? PaymentTime { get; set; }

    /// <summary>Payment group/mode of the payment. Example - UPI, CREDIT_CARD.</summary>
    [JsonProperty("payment_group")]
    public string? PaymentGroup { get; set; }

    /// <summary>Service charge applicable for the payment.</summary>
    [JsonProperty("payment_service_charge")]
    public decimal? PaymentServiceCharge { get; set; }

    /// <summary>Service tax applicable on the payment.</summary>
    [JsonProperty("payment_service_tax")]
    public decimal? PaymentServiceTax { get; set; }

    /// <summary>Cashfree Payments unique ID to identify a payment.</summary>
    [JsonProperty("cf_payment_id")]
    public string? CfPaymentId { get; set; }

    /// <summary>Status of the Payment.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Forex Conversion Service Charge.</summary>
    [JsonProperty("forex_conversion_handling_charge")]
    public decimal? ForexConversionHandlingCharge { get; set; }

    /// <summary>Forex Conversion Service Tax.</summary>
    [JsonProperty("forex_conversion_handling_tax")]
    public decimal? ForexConversionHandlingTax { get; set; }

    /// <summary>Forex Charges Currency type - INR.</summary>
    [JsonProperty("charges_currency")]
    public string? ChargesCurrency { get; set; }
}
