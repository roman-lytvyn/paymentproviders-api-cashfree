using PaymentProviders.Api.Cashfree.Webhooks;
using System.Reflection;
using PaymentProviders.Api.Cashfree.Webhooks;

namespace PaymentProviders.Api.Cashfree.IntegrationTests;

/// <summary>
/// The event types of <see cref="CashfreeWebhookEventTypes"/> no test can have delivered by the sandbox, each with the
/// reason. The others are delivered for real, see <see cref="WebhookDeliveryTests"/>.
/// </summary>
public static class WebhookLimits
{
	private const string NeedsBankSide = "Raised by the bank or by Cashfree's back office, which the sandbox cannot trigger.";

	public static IReadOnlyDictionary<string, string> Reasons { get; } = new Dictionary<string, string>
	{
		[CashfreeWebhookEventTypes.SettlementSuccess] = "Settlements are not run for sandbox payments.",
		[CashfreeWebhookEventTypes.DisputeCreated] = NeedsBankSide,
		[CashfreeWebhookEventTypes.DisputeUpdated] = NeedsBankSide,
		[CashfreeWebhookEventTypes.DisputeClosed] = NeedsBankSide,
		[CashfreeWebhookEventTypes.PaymentLink] = "Raised when a customer pays through the hosted link page, which no API call can do.",
		[CashfreeWebhookEventTypes.InstrumentActive] = "Needs a card saved through a hosted checkout.",
	};

	/// <summary>The event types the delivery tests receive.</summary>
	public static IReadOnlyCollection<string> Delivered { get; } = new[]
	{
		CashfreeWebhookEventTypes.PaymentSuccess,
		CashfreeWebhookEventTypes.PaymentFailed,
		CashfreeWebhookEventTypes.PaymentUserDropped,
		CashfreeWebhookEventTypes.RefundStatus,
	};

	/// <summary>The event types that were really received during this run.</summary>
	public static System.Collections.Concurrent.ConcurrentBag<string> Received { get; } = new();

	/// <summary>Every event type constant of the library, so that a new one cannot be left out.</summary>
	public static IEnumerable<string> LibraryEventTypes() =>
		typeof(CashfreeWebhookEventTypes).GetFields(BindingFlags.Public | BindingFlags.Static).Select(field => (string)field.GetRawConstantValue()!);
}
