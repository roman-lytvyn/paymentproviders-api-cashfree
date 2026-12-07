using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class SettlementReconEntityDataInnerOrderDetails
{
    /// <summary>Unique order ID. Alphanumeric and only '-' and '_' allowed.</summary>
    [JsonProperty("order_id")]
    public string? OrderId { get; set; }

    /// <summary>The amount which was passed at the order creation time.</summary>
    [JsonProperty("order_amount")]
    public decimal? OrderAmount { get; set; }

    /// <summary>Order Currency type - INR.</summary>
    [JsonProperty("order_currency")]
    public string? OrderCurrency { get; set; }

    /// <summary>The order tags provided during order creation.</summary>
    [JsonProperty("order_tags")]
    public Dictionary<string, dynamic>? OrderTags { get; set; }
}
