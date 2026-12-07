using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class OrderSettlementEntityOrderDetails
{
    /// <summary>Unique order ID.</summary>
    [JsonProperty("order_id")]
    public string? OrderId { get; set; }

    /// <summary>The amount which was passed at the order creation time.</summary>
    [JsonProperty("order_amount")]
    public decimal? OrderAmount { get; set; }

    /// <summary>Currency of the order.</summary>
    [JsonProperty("order_currency")]
    public string? OrderCurrency { get; set; }

    /// <summary>The order tags provided during order creation.</summary>
    [JsonProperty("order_tags")]
    public Dictionary<string, dynamic>? OrderTags { get; set; }
}
