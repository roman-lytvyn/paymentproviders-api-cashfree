using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Webhooks;

/// <summary>The payment gateway that processed a payment.</summary>
public class CashfreeWebhookGatewayDetails
{
	/// <summary>The name of the gateway.</summary>
	[JsonProperty("gateway_name")]
	public string? GatewayName { get; set; }

	/// <summary>The id of the order at the gateway.</summary>
	[JsonProperty("gateway_order_id")]
	public string? GatewayOrderId { get; set; }

	/// <summary>The reference of the order at the gateway.</summary>
	[JsonProperty("gateway_order_reference_id")]
	public string? GatewayOrderReferenceId { get; set; }

	/// <summary>The id of the payment at the gateway.</summary>
	[JsonProperty("gateway_payment_id")]
	public string? GatewayPaymentId { get; set; }

	/// <summary>The status code of the gateway.</summary>
	[JsonProperty("gateway_status_code")]
	public string? GatewayStatusCode { get; set; }

	/// <summary>The settlement reference of the gateway.</summary>
	[JsonProperty("gateway_settlement")]
	public string? GatewaySettlement { get; set; }

	/// <summary>The reference name of the gateway.</summary>
	[JsonProperty("gateway_reference_name")]
	public string? GatewayReferenceName { get; set; }
}
