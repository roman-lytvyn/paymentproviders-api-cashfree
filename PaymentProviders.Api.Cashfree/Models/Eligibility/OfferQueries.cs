using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Offer Query Object.</summary>
public class OfferQueries
{
    /// <summary>OrderId of the order. Either of <c>order_id</c> or <c>order_amount</c> is mandatory.</summary>
    [JsonProperty("order_id")]
    public string? OrderId { get; set; }

    /// <summary>Amount of the order. OrderId of the order. Either of <c>order_id</c> or <c>order_amount</c> is mandatory.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }
}
