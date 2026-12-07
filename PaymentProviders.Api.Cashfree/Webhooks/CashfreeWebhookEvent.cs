using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace PaymentProviders.Api.Cashfree.Webhooks;

/// <summary>The body of a webhook: the event that happened.</summary>
public class CashfreeWebhookEvent
{
	/// <summary>The type of the event, for example <c>PAYMENT_SUCCESS_WEBHOOK</c>.</summary>
	[JsonProperty("type")]
	public string? Type { get; set; }

	/// <summary>The object the event is about; its fields depend on <see cref="Type"/>.</summary>
	[JsonProperty("data")]
	public Dictionary<string, dynamic>? Data { get; set; }
}
