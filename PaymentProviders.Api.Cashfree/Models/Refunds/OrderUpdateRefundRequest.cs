using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>update refund request object.</summary>
public class OrderUpdateRefundRequest
{
    /// <summary>Allowed values: ["CANCELLED"].</summary>
    [JsonProperty("refund_status")]
    public string? RefundStatus { get; set; }

    /// <summary>Add remarks for your reference.</summary>
    [JsonProperty("remarks")]
    public string? Remarks { get; set; }
}
