using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class ReconEntityDataInnerRefundDetails
{
    /// <summary>Date and time when the refund was processed.</summary>
    [JsonProperty("refund_processed_at")]
    public string? RefundProcessedAt { get; set; }

    /// <summary>The bank reference number for refund.</summary>
    [JsonProperty("refund_arn")]
    public string? RefundArn { get; set; }

    /// <summary>A refund note for your reference.</summary>
    [JsonProperty("refund_note")]
    public string? RefundNote { get; set; }

    /// <summary>An unique ID associated with the refund.</summary>
    [JsonProperty("refund_id")]
    public string? RefundId { get; set; }
}
