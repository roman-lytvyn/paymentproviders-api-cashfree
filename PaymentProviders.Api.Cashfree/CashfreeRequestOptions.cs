namespace PaymentProviders.Api.Cashfree;

/// <summary>Headers of a single call.</summary>
public class CashfreeRequestOptions
{
	/// <summary>
	/// A unique identifier (<c>x-idempotency-key</c>) that makes a failed or timed-out call safe to repeat without
	/// repeating its effect. Not sent when not set.
	/// </summary>
	public string? IdempotencyKey { get; set; }

	/// <summary>An identifier of the call (<c>x-request-id</c>) that Cashfree support can use to find it. Not sent when not set.</summary>
	public string? RequestId { get; set; }
}
