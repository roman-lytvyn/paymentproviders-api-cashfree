using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PaymentProviders.Api.Cashfree.Models;

namespace PaymentProviders.Api.Cashfree.Webhooks;

/// <summary>The content of a webhook. Each event type fills the members that belong to it and leaves the others empty.</summary>
public class CashfreeWebhookData
{
	/// <summary>The order of a payment event.</summary>
	[JsonProperty("order")]
	public CashfreeWebhookOrder? Order { get; set; }

	/// <summary>The payment of a payment event.</summary>
	[JsonProperty("payment")]
	public PaymentEntity? Payment { get; set; }

	/// <summary>The customer of a payment or dispute event.</summary>
	[JsonProperty("customer_details")]
	public CustomerDetailsResponse? CustomerDetails { get; set; }

	/// <summary>Why a payment failed.</summary>
	[JsonProperty("error_details")]
	public CashfreeWebhookError? ErrorDetails { get; set; }

	/// <summary>The payment gateway that processed a payment.</summary>
	[JsonProperty("payment_gateway_details")]
	public CashfreeWebhookGatewayDetails? PaymentGatewayDetails { get; set; }

	/// <summary>The offers applied to a payment.</summary>
	[JsonProperty("payment_offers")]
	public List<OfferEntity>? PaymentOffers { get; set; }

	/// <summary>The refund of a refund event.</summary>
	[JsonProperty("refund")]
	public RefundEntity? Refund { get; set; }

	/// <summary>The settlement of a settlement event.</summary>
	[JsonProperty("settlement")]
	public CashfreeWebhookSettlement? Settlement { get; set; }

	/// <summary>The dispute of a dispute event.</summary>
	[JsonProperty("dispute")]
	public DisputesEntity? Dispute { get; set; }

	/// <summary>The order a dispute is about.</summary>
	[JsonProperty("order_details")]
	public OrderDetailsInDisputesEntity? OrderDetails { get; set; }

	/// <summary>The instrument of an instrument event.</summary>
	[JsonProperty("instrument")]
	public InstrumentEntity? Instrument { get; set; }

	/// <summary>Everything the event carries that has no member of its own, as received.</summary>
	[JsonExtensionData]
	public IDictionary<string, JToken>? Other { get; set; }
}
