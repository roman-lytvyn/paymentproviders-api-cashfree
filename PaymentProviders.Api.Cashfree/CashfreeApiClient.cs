using PaymentProviders.Api.Core;
using PaymentProviders.Api.Cashfree.Auth;
using PaymentProviders.Api.Cashfree.Transport;

namespace PaymentProviders.Api.Cashfree;

/// <summary>
/// Entry point of the Cashfree Payment Gateway API. Each resource is a property with its operations; every call
/// returns a <see cref="CashfreeResponse{T}"/> and never throws for API errors. Create it once and share it.
/// </summary>
public sealed partial class CashfreeApiClient
{
	/// <summary>Creates the client.</summary>
	/// <param name="settings">Client id, client secret and client options.</param>
	/// <param name="logger">Receives every request and response, including the credentials.</param>
	/// <param name="innerHandler">Handler that performs the requests; a new <see cref="HttpClientHandler"/> when omitted.</param>
	public CashfreeApiClient(CashfreeApiSettings settings, IApiLogger? logger = null, HttpMessageHandler? innerHandler = null)
	{
		if (settings == null)
			throw new ArgumentNullException(nameof(settings));
		if (string.IsNullOrWhiteSpace(settings.ClientId) || string.IsNullOrWhiteSpace(settings.ClientSecret))
			throw new ArgumentException("ClientId and ClientSecret are required.", nameof(settings));

		var address = settings.Environment == CashfreeEnvironment.Production ? "https://api.cashfree.com/pg" : "https://sandbox.cashfree.com/pg";
		HttpMessageHandler transportHandler = new CashfreeAuthHandler(settings, innerHandler ?? new HttpClientHandler());
		var handler = logger != null ? new HttpLoggingHandler(logger, transportHandler) : transportHandler;
		var httpClient = new HttpClient(handler) { BaseAddress = new Uri(address) };
		httpClient.DefaultRequestHeaders.UserAgent.Add(new System.Net.Http.Headers.ProductInfoHeaderValue("PaymentProviders.Api.Cashfree", typeof(CashfreeApiClient).Assembly.GetName().Version?.ToString(3)));
		if (settings.Timeout != null)
			httpClient.Timeout = settings.Timeout.Value;

		CreateServices(new CashfreeTransport(settings, _ => httpClient));
	}

	/// <summary>Creates a client. The sandbox is the default; pass <see cref="CashfreeEnvironment.Production"/> to move real money.</summary>
	/// <param name="clientId">The client id.</param>
	/// <param name="clientSecret">The client secret.</param>
	/// <param name="environment">The environment to use.</param>
	public static CashfreeApiClient Create(string clientId, string clientSecret, CashfreeEnvironment environment = CashfreeEnvironment.Sandbox) =>
		new(new CashfreeApiSettings { ClientId = clientId, ClientSecret = clientSecret, Environment = environment });
}
