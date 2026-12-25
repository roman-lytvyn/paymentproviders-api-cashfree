using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class CreateLinkRequest
{
    /// <summary>Unique Identifier (provided by merchant) for the Link. Alphanumeric and only - and _ allowed (50 character limit). Use this for other link-related APIs.</summary>
    [JsonProperty("link_id")]
    public string? LinkId { get; set; }

    /// <summary>Amount to be collected using this link. Provide upto two decimals for paise.</summary>
    [JsonProperty("link_amount")]
    public decimal? LinkAmount { get; set; }

    /// <summary>Currency for the payment link. Default is INR. Submit Support Form to enable new currencies.</summary>
    [JsonProperty("link_currency")]
    public string? LinkCurrency { get; set; }

    /// <summary>A brief description for which payment must be collected. This is shown to the customer.</summary>
    [JsonProperty("link_purpose")]
    public string? LinkPurpose { get; set; }

    /// <summary>Payment link customer entity.</summary>
    [JsonProperty("customer_details")]
    public LinkCustomerDetailsEntity? CustomerDetails { get; set; }

    /// <summary>If "true", customer can make partial payments for the link.</summary>
    [JsonProperty("link_partial_payments")]
    public bool? LinkPartialPayments { get; set; }

    /// <summary>Minimum amount in first installment that needs to be paid by the customer if partial payments are enabled. This should be less than the link_amount.</summary>
    [JsonProperty("link_minimum_partial_amount")]
    public decimal? LinkMinimumPartialAmount { get; set; }

    /// <summary>Time after which the link expires. Customers will not be able to make the payment beyond the time specified here. You can provide them in a valid ISO 8601 time format. Default is 30 days.</summary>
    [JsonProperty("link_expiry_time")]
    public string? LinkExpiryTime { get; set; }

    /// <summary>Payment link Notify Object for SMS and Email.</summary>
    [JsonProperty("link_notify")]
    public LinkNotifyEntity? LinkNotify { get; set; }

    /// <summary>If "true", reminders will be sent to customers for collecting payments.</summary>
    [JsonProperty("link_auto_reminders")]
    public bool? LinkAutoReminders { get; set; }

    /// <summary>Key-value pair that can be used to store additional information about the entity. Maximum 5 key-value pairs.</summary>
    [JsonProperty("link_notes")]
    public Dictionary<string, string>? LinkNotes { get; set; }

    /// <summary>Payment link meta information object.</summary>
    [JsonProperty("link_meta")]
    public LinkMetaResponseEntity? LinkMeta { get; set; }

    /// <summary>If you have Easy split enabled in your Cashfree account then you can use this option to split the order amount.</summary>
    [JsonProperty("order_splits")]
    public List<VendorSplit>? OrderSplits { get; set; }

    /// <summary>Enable or disable invoice generation for this payment link.</summary>
    [JsonProperty("enable_invoice")]
    public bool? EnableInvoice { get; set; }

    /// <summary>Use to create a subscription for a customer.</summary>
    [JsonProperty("subscription")]
    public Subscription? Subscription { get; set; }
}
