using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>How fast refund has to be proecessed.</summary>
public class RefundSpeed
{
    /// <summary>Requested speed of refund.</summary>
    [JsonProperty("requested")]
    public string? Requested { get; set; }

    /// <summary>Accepted speed of refund.</summary>
    [JsonProperty("accepted")]
    public string? Accepted { get; set; }

    /// <summary>Processed speed of refund.</summary>
    [JsonProperty("processed")]
    public string? Processed { get; set; }

    /// <summary>Error message, if any for refund_speed request.</summary>
    [JsonProperty("message")]
    public string? Message { get; set; }
}
