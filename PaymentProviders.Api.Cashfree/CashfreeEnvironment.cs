namespace PaymentProviders.Api.Cashfree;

/// <summary>The Cashfree environment a client talks to.</summary>
public enum CashfreeEnvironment
{
	/// <summary>The sandbox: <c>sandbox.cashfree.com/pg</c>.</summary>
	Sandbox,

	/// <summary>The production environment: <c>api.cashfree.com/pg</c>.</summary>
	Production
}
