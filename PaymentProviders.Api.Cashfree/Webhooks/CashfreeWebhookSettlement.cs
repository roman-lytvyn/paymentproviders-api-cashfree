using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Webhooks;

/// <summary>The settlement a settlement event is about.</summary>
public class CashfreeWebhookSettlement
{
	/// <summary>The Cashfree id of the payment.</summary>
	[JsonProperty("cf_payment_id")]
	public string? CfPaymentId { get; set; }

	/// <summary>The Cashfree id of the settlement.</summary>
	[JsonProperty("cf_settlement_id")]
	public string? CfSettlementId { get; set; }

	/// <summary>The currency of the settlement.</summary>
	[JsonProperty("settlement_currency")]
	public string? SettlementCurrency { get; set; }

	/// <summary>The order id of the payment.</summary>
	[JsonProperty("order_id")]
	public string? OrderId { get; set; }

	/// <summary>The kind of entity, <c>settlement</c>.</summary>
	[JsonProperty("entity")]
	public string? Entity { get; set; }

	/// <summary>The amount of the order.</summary>
	[JsonProperty("order_amount")]
	public decimal? OrderAmount { get; set; }

	/// <summary>When the payment was made.</summary>
	[JsonProperty("payment_time")]
	public string? PaymentTime { get; set; }

	/// <summary>The fee Cashfree charged.</summary>
	[JsonProperty("service_charge")]
	public decimal? ServiceCharge { get; set; }

	/// <summary>The tax on the fee.</summary>
	[JsonProperty("service_tax")]
	public decimal? ServiceTax { get; set; }

	/// <summary>The amount settled.</summary>
	[JsonProperty("settlement_amount")]
	public decimal? SettlementAmount { get; set; }

	/// <summary>The id of the settlement.</summary>
	[JsonProperty("settlement_id")]
	public long? SettlementId { get; set; }

	/// <summary>The id of the transfer.</summary>
	[JsonProperty("transfer_id")]
	public long? TransferId { get; set; }

	/// <summary>When the money was transferred.</summary>
	[JsonProperty("transfer_time")]
	public string? TransferTime { get; set; }

	/// <summary>The bank reference (UTR) of the transfer.</summary>
	[JsonProperty("transfer_utr")]
	public string? TransferUtr { get; set; }
}
