using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Webhooks;

/// <summary>The body of a webhook: the event that happened. Read it with <see cref="CashfreeWebhookVerifier.Parse"/>.</summary>
[JsonConverter(typeof(CashfreeWebhookEventConverter))]
public class CashfreeWebhookEvent
{
	/// <summary>The type of the event, one of <see cref="CashfreeWebhookEventTypes"/>.</summary>
	[JsonProperty("type")]
	public string? Type { get; set; }

	/// <summary>When the event happened, as Cashfree wrote it, for example <c>2025-01-08T10:05:00+05:30</c>.</summary>
	[JsonProperty("event_time")]
	public string? EventTime { get; set; }

	/// <summary>What the event is about; the members set depend on <see cref="Type"/>.</summary>
	[JsonProperty("data")]
	public CashfreeWebhookData? Data { get; set; }
}
