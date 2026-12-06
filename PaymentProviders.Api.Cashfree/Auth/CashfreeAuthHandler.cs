namespace PaymentProviders.Api.Cashfree.Auth;

/// <summary>Adds <c>x-client-id</c>, <c>x-client-secret</c> and <c>x-api-version</c> to every request.</summary>
internal sealed class CashfreeAuthHandler : DelegatingHandler
{
	private readonly CashfreeApiSettings _settings;

	public CashfreeAuthHandler(CashfreeApiSettings settings, HttpMessageHandler inner) : base(inner) => _settings = settings;

	protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		request.Headers.Remove("x-client-id");
		request.Headers.Remove("x-client-secret");
		request.Headers.Remove("x-api-version");
		request.Headers.TryAddWithoutValidation("x-client-id", _settings.ClientId);
		request.Headers.TryAddWithoutValidation("x-client-secret", _settings.ClientSecret);
		request.Headers.TryAddWithoutValidation("x-api-version", _settings.ApiVersion);
		return base.SendAsync(request, cancellationToken);
	}
}
