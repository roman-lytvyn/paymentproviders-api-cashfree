using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Payment Method Query Object.</summary>
public class PaymentMethodsQueries
{
    /// <summary>Amount of the order.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>OrderId of the order. Either of <c>order_id</c> or <c>order_amount</c> is mandatory.</summary>
    [JsonProperty("order_id")]
    public string? OrderId { get; set; }
}
