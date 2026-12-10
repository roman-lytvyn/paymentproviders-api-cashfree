using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Webhooks;

/// <summary>The order a payment event is about.</summary>
public class CashfreeWebhookOrder
{
	/// <summary>The order id you gave the order.</summary>
	[JsonProperty("order_id")]
	public string? OrderId { get; set; }

	/// <summary>The amount of the order.</summary>
	[JsonProperty("order_amount")]
	public decimal? OrderAmount { get; set; }

	/// <summary>The currency of the order.</summary>
	[JsonProperty("order_currency")]
	public string? OrderCurrency { get; set; }

	/// <summary>The tags of the order.</summary>
	[JsonProperty("order_tags")]
	public Dictionary<string, string>? OrderTags { get; set; }
}
