namespace PaymentProviders.Api.Cashfree.Webhooks;

/// <summary>The values of <see cref="CashfreeWebhookEvent.Type"/> Cashfree documents.</summary>
public static class CashfreeWebhookEventTypes
{
	/// <summary>A payment succeeded.</summary>
	public const string PaymentSuccess = "PAYMENT_SUCCESS_WEBHOOK";

	/// <summary>A payment failed.</summary>
	public const string PaymentFailed = "PAYMENT_FAILED_WEBHOOK";

	/// <summary>The customer left the payment page without paying.</summary>
	public const string PaymentUserDropped = "PAYMENT_USER_DROPPED_WEBHOOK";

	/// <summary>The status of a refund changed.</summary>
	public const string RefundStatus = "REFUND_STATUS_WEBHOOK";

	/// <summary>A settlement was paid out.</summary>
	public const string SettlementSuccess = "SETTLEMENT_SUCCESS";

	/// <summary>A dispute was opened.</summary>
	public const string DisputeCreated = "DISPUTE_CREATED";

	/// <summary>A dispute changed.</summary>
	public const string DisputeUpdated = "DISPUTE_UPDATED";

	/// <summary>A dispute was closed.</summary>
	public const string DisputeClosed = "DISPUTE_CLOSED";

	/// <summary>The status of a payment link changed.</summary>
	public const string PaymentLink = "PAYMENT_LINK_EVENT";

	/// <summary>A saved instrument became active.</summary>
	public const string InstrumentActive = "INSTRUMENT_ACTIVE_WEBHOOK";
}
