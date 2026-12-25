using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Cashfree.Transport;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>The refund entity.</summary>
public class RefundEntity
{
    /// <summary>Cashfree Payments ID of the payment for which refund is initiated.</summary>
    [JsonProperty("cf_payment_id")]
    public string? CfPaymentId { get; set; }

    /// <summary>Cashfree Payments ID for a refund.</summary>
    [JsonProperty("cf_refund_id")]
    public string? CfRefundId { get; set; }

    /// <summary>Merchant’s order Id of the order for which refund is initiated.</summary>
    [JsonProperty("order_id")]
    public string? OrderId { get; set; }

    /// <summary>Merchant’s refund ID of the refund.</summary>
    [JsonProperty("refund_id")]
    public string? RefundId { get; set; }

    /// <summary>Type of object.</summary>
    [JsonProperty("entity")]
    public string? Entity { get; set; }

    /// <summary>Amount that is refunded.</summary>
    [JsonProperty("refund_amount")]
    public decimal? RefundAmount { get; set; }

    /// <summary>Currency of the refund amount.</summary>
    [JsonProperty("refund_currency")]
    public string? RefundCurrency { get; set; }

    /// <summary>Note added by merchant for the refund.</summary>
    [JsonProperty("refund_note")]
    public string? RefundNote { get; set; }

    /// <summary>This can be one of ["SUCCESS", "PENDING", "CANCELLED", "ONHOLD", "FAILED"].</summary>
    /// <seealso cref="RefundEntityRefundStatus"/>
    [JsonProperty("refund_status")]
    public string? RefundStatus { get; set; }

    /// <summary>The bank reference number for refund.</summary>
    [JsonProperty("refund_arn")]
    public string? RefundArn { get; set; }

    /// <summary>Charges in INR for processing refund.</summary>
    [JsonProperty("refund_charge")]
    public decimal? RefundCharge { get; set; }

    /// <summary>Description of refund status.</summary>
    [JsonProperty("status_description")]
    public string? StatusDescription { get; set; }

    /// <summary>Key-value pair that can be used to store additional information about the entity. Maximum 5 key-value pairs.</summary>
    [JsonProperty("metadata")]
    [JsonConverter(typeof(FreeFormMapConverter))]
    public Dictionary<string, string>? Metadata { get; set; }

    [JsonProperty("refund_splits")]
    public List<VendorSplit>? RefundSplits { get; set; }

    /// <summary>This can be one of ["PAYMENT_AUTO_REFUND", "MERCHANT_INITIATED", "UNRECONCILED_AUTO_REFUND"].</summary>
    /// <seealso cref="RefundEntityRefundType"/>
    [JsonProperty("refund_type")]
    public string? RefundType { get; set; }

    /// <summary>Method or speed of processing refund.</summary>
    [JsonProperty("refund_mode")]
    public string? RefundMode { get; set; }

    /// <summary>Time of refund creation.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Time when refund was processed successfully.</summary>
    [JsonProperty("processed_at")]
    public string? ProcessedAt { get; set; }

    /// <summary>How fast refund has to be proecessed.</summary>
    [JsonProperty("refund_speed")]
    public RefundSpeed? RefundSpeed { get; set; }

    /// <summary>Cashfree forex conversion charges for refund processing.</summary>
    [JsonProperty("forex_conversion_handling_charge")]
    public decimal? ForexConversionHandlingCharge { get; set; }

    /// <summary>Cashfree forex conversion tax for refund processing.</summary>
    [JsonProperty("forex_conversion_handling_tax")]
    public decimal? ForexConversionHandlingTax { get; set; }

    /// <summary>Cashfree forex conversion rate for refund processing.</summary>
    [JsonProperty("forex_conversion_rate")]
    public decimal? ForexConversionRate { get; set; }

    /// <summary>Cashfree refund charges currency for a refund.</summary>
    [JsonProperty("charges_currency")]
    public string? ChargesCurrency { get; set; }
}
