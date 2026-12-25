using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Order delivery Status associated with order.</summary>
public class OrderDeliveryStatus
{
    /// <summary>Delivery status of order.</summary>
    /// <seealso cref="OrderDeliveryStatusStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Reason of provided order delivery status. This is optional field.</summary>
    [JsonProperty("reason")]
    public string? Reason { get; set; }
}
