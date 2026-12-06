namespace PaymentProviders.Api.Cashfree;

/// <summary>The outcome of a Cashfree call that answers with a body.</summary>
public class CashfreeResponse<T> : CashfreeResponse
{
	/// <summary>The parsed body of a successful call; empty when Cashfree answered without one.</summary>
	public T? Value { get; set; }
}
