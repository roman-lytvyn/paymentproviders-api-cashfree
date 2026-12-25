namespace PaymentProviders.Api.Cashfree;

/// <summary>The error Cashfree returned with a failed call.</summary>
public class CashfreeError
{
	/// <summary>The type of the error, for example <c>invalid_request_error</c>.</summary>
	public string? Type { get; set; }

	/// <summary>The code of the error.</summary>
	public string? Code { get; set; }

	/// <summary>The description of the error.</summary>
	public string? Message { get; set; }

	/// <summary>A pointer to the help for the error.</summary>
	public string? Help { get; set; }

	public override string ToString() => string.Join(" ",
		new[] { Code, Message }.Where(text => !string.IsNullOrEmpty(text)));
}
