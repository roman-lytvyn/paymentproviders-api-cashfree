using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class LinkEntity
{
    [JsonProperty("cf_link_id")]
    public string? CfLinkId { get; set; }

    [JsonProperty("link_id")]
    public string? LinkId { get; set; }

    [JsonProperty("link_status")]
    public string? LinkStatus { get; set; }

    [JsonProperty("link_currency")]
    public string? LinkCurrency { get; set; }

    [JsonProperty("link_amount")]
    public decimal? LinkAmount { get; set; }

    [JsonProperty("link_amount_paid")]
    public decimal? LinkAmountPaid { get; set; }

    [JsonProperty("link_partial_payments")]
    public bool? LinkPartialPayments { get; set; }

    [JsonProperty("link_minimum_partial_amount")]
    public decimal? LinkMinimumPartialAmount { get; set; }

    [JsonProperty("link_purpose")]
    public string? LinkPurpose { get; set; }

    [JsonProperty("link_created_at")]
    public string? LinkCreatedAt { get; set; }

    /// <summary>Payment link customer entity.</summary>
    [JsonProperty("customer_details")]
    public LinkCustomerDetailsEntity? CustomerDetails { get; set; }

    /// <summary>Payment link meta information object.</summary>
    [JsonProperty("link_meta")]
    public LinkMetaResponseEntity? LinkMeta { get; set; }

    [JsonProperty("link_url")]
    public string? LinkUrl { get; set; }

    [JsonProperty("link_expiry_time")]
    public string? LinkExpiryTime { get; set; }

    /// <summary>Key-value pair that can be used to store additional information about the entity. Maximum 5 key-value pairs.</summary>
    [JsonProperty("link_notes")]
    public Dictionary<string, object>? LinkNotes { get; set; }

    [JsonProperty("link_auto_reminders")]
    public bool? LinkAutoReminders { get; set; }

    /// <summary>Payment link Notify Object for SMS and Email.</summary>
    [JsonProperty("link_notify")]
    public LinkNotifyEntity? LinkNotify { get; set; }

    /// <summary>Base64 encoded string for payment link. You can scan with camera to open a link in the browser to complete the payment.</summary>
    [JsonProperty("link_qrcode")]
    public string? LinkQrcode { get; set; }

    [JsonProperty("order_splits")]
    public List<VendorSplit>? OrderSplits { get; set; }

    /// <summary>Payment link subscription object for recurring payments.</summary>
    [JsonProperty("subscription")]
    public LinkSubscriptionEntity? Subscription { get; set; }
}
