namespace PaymentProviders.Api.Cashfree.UnitTests;

public static class TestClient
{
	public const string ClientId = "id_1";
	public const string ClientSecret = "cs_1";

	public static CashfreeApiClient Client(this StubHandler stub) =>
		new(new CashfreeApiSettings { ClientId = ClientId, ClientSecret = ClientSecret }, innerHandler: stub);

	public static void AssertSignedIn(HttpRequestMessage request)
	{
		Assert.That(request.Headers.GetValues("x-client-id"), Is.EqualTo(new[] { ClientId }));
		Assert.That(request.Headers.GetValues("x-client-secret"), Is.EqualTo(new[] { ClientSecret }));
		Assert.That(request.Headers.GetValues("x-api-version").Single(), Is.Not.Empty);
		Assert.That(request.RequestUri!.Host, Is.EqualTo("sandbox.cashfree.com"));
	}
}
