using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>create refund request object.</summary>
public class OrderCreateRefundRequest
{
    /// <summary>Amount to be refunded. Should be lesser than or equal to the transaction amount. (Decimals allowed).</summary>
    [JsonProperty("refund_amount")]
    public decimal? RefundAmount { get; set; }

    /// <summary>An unique ID to associate the refund with. Provie alphanumeric values.</summary>
    [JsonProperty("refund_id")]
    public string? RefundId { get; set; }

    /// <summary>A refund note for your reference. To simulate refund status in Sandbox, pass SUCCESS, FAILED, PENDING, or ACTIVE in the refund_note field. This is a case-sensitive parameter.</summary>
    [JsonProperty("refund_note")]
    public string? RefundNote { get; set; }

    /// <summary>Speed at which the refund is processed. It's an optional field with default being STANDARD.</summary>
    /// <seealso cref="OrderCreateRefundRequestRefundSpeed"/>
    [JsonProperty("refund_speed")]
    public string? RefundSpeed { get; set; }

    [JsonProperty("refund_splits")]
    public List<OrderCreateRefundRequestRefundSplitsInner>? RefundSplits { get; set; }
}
