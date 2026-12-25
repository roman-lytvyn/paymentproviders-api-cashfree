namespace PaymentProviders.Api.Cashfree;

/// <summary>Connection settings of a <see cref="CashfreeApiClient"/>.</summary>
public class CashfreeApiSettings
{
	/// <summary>The client id (App ID), sent as <c>x-client-id</c> on every call.</summary>
	public string ClientId { get; set; } = null!;

	/// <summary>The client secret (Secret Key), sent as <c>x-client-secret</c> on every call and used to verify webhooks.</summary>
	public string ClientSecret { get; set; } = null!;

	/// <summary>The environment to use; the sandbox when not set.</summary>
	public CashfreeEnvironment Environment { get; set; } = CashfreeEnvironment.Sandbox;

	/// <summary>The version of the API, in the form <c>YYYY-MM-DD</c>, sent as <c>x-api-version</c> on every call.</summary>
	public string ApiVersion { get; set; } = "2026-01-01";

	/// <summary>How long to wait for an answer. When not set, the <see cref="System.Net.Http.HttpClient"/> default of 100 seconds applies.</summary>
	public TimeSpan? Timeout { get; set; }
}
