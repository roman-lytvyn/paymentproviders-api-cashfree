using System.Net;

namespace PaymentProviders.Api.Cashfree;

/// <summary>The outcome of one Cashfree call. API errors are returned here, not thrown.</summary>
public partial class CashfreeResponse
{
	public HttpStatusCode StatusCode { get; set; }

	/// <summary>The error Cashfree returned, when the call failed.</summary>
	public CashfreeError? Error { get; set; }

	public bool IsSuccess => Error == null && (int)StatusCode >= 200 && (int)StatusCode < 300;
}
