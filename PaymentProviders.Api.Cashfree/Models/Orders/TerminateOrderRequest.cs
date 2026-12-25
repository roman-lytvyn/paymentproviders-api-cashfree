using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Request to terminate an active order at Cashfree.</summary>
public class TerminateOrderRequest
{
    /// <summary>To terminate an order, pass order_status as "TERMINATED". Please note, order might not be terminated - confirm with the order_status in response. "TERMINATION_REQUESTED" states that the request is recieved and we are working on it. If the order terminates successfully, status will change to "TERMINATED". Incase there's any active transaction which moved to success - order might not get terminated.</summary>
    [JsonProperty("order_status")]
    public string? OrderStatus { get; set; }
}
