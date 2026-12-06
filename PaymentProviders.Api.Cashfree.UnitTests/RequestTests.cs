using System.Net;

namespace PaymentProviders.Api.Cashfree.UnitTests;

public class RequestTests
{
	private static string Header(HttpRequestMessage request, string name) => request.Headers.GetValues(name).Single();

	[Test]
	public async Task SendsTheCredentialsAndTheApiVersionOnEveryCall()
	{
		var stub = new StubHandler();

		await stub.Client().Orders.GetAsync("order_1");

		var request = stub.Requests.Single();
		Assert.That(request.Method, Is.EqualTo(HttpMethod.Get));
		Assert.That(request.RequestUri!.AbsoluteUri, Is.EqualTo("https://sandbox.cashfree.com/pg/orders/order_1"));
		Assert.That(Header(request, "x-client-id"), Is.EqualTo("id_1"));
		Assert.That(Header(request, "x-client-secret"), Is.EqualTo("cs_1"));
		Assert.That(Header(request, "x-api-version"), Is.EqualTo("2026-01-01"));
	}

	[Test]
	public async Task SendsTheConfiguredApiVersion()
	{
		var stub = new StubHandler();
		var client = new CashfreeApiClient(new CashfreeApiSettings { ClientId = "a", ClientSecret = "b", ApiVersion = "2023-08-01" }, innerHandler: stub);

		await client.Orders.GetAsync("order_1");

		Assert.That(Header(stub.Requests.Single(), "x-api-version"), Is.EqualTo("2023-08-01"));
	}

	[Test]
	public async Task SendsTheBodyAsJson()
	{
		var stub = new StubHandler();

		await stub.Client().Orders.CreateAsync(new Models.CreateOrderRequest
		{
			OrderAmount = 10.5m,
			OrderCurrency = "INR",
			CustomerDetails = new Models.CustomerDetails { CustomerId = "customer_1", CustomerPhone = "9999999999" }
		});

		var request = stub.Requests.Single();
		Assert.That(request.Method, Is.EqualTo(HttpMethod.Post));
		Assert.That(request.RequestUri!.AbsolutePath, Is.EqualTo("/pg/orders"));
		Assert.That(stub.Bodies.Single(), Does.Contain("\"order_amount\":10.5").And.Contain("\"customer_id\":\"customer_1\""));
		Assert.That(stub.ContentTypes.Single(), Does.StartWith("application/json"));
	}

	[Test]
	public async Task SendsTheQueryString()
	{
		var stub = new StubHandler();

		await stub.Client().Instruments.ListAsync("customer_1", "card");

		Assert.That(stub.Requests.Single().RequestUri!.PathAndQuery, Is.EqualTo("/pg/customers/customer_1/instruments?instrument_type=card"));
	}

	[Test]
	public async Task SendsTheRequestOptionsOnlyWhenSet()
	{
		var stub = new StubHandler();
		var client = stub.Client();

		await client.Orders.GetAsync("order_1");
		await client.Orders.GetAsync("order_1", new CashfreeRequestOptions { IdempotencyKey = "key-1", RequestId = "request-1" });

		Assert.That(stub.Requests[0].Headers.Contains("x-idempotency-key"), Is.False);
		Assert.That(stub.Requests[0].Headers.Contains("x-request-id"), Is.False);
		Assert.That(Header(stub.Requests[1], "x-idempotency-key"), Is.EqualTo("key-1"));
		Assert.That(Header(stub.Requests[1], "x-request-id"), Is.EqualTo("request-1"));
	}

	[Test]
	public async Task UsesTheProductionAddressWhenAsked()
	{
		var stub = new StubHandler();
		var client = new CashfreeApiClient(new CashfreeApiSettings { ClientId = "a", ClientSecret = "b", Environment = CashfreeEnvironment.Production }, innerHandler: stub);

		await client.Orders.GetAsync("order_1");

		Assert.That(stub.Requests.Single().RequestUri!.AbsoluteUri, Is.EqualTo("https://api.cashfree.com/pg/orders/order_1"));
	}

	[Test]
	public async Task ReadsASuccessfulAnswer()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.OK,
			"{\"cf_order_id\":\"123\",\"order_id\":\"order_1\",\"order_amount\":12.5,\"order_currency\":\"INR\",\"order_status\":\"ACTIVE\",\"payment_session_id\":\"session_1\"}"));

		var result = await stub.Client().Orders.GetAsync("order_1");

		Assert.That(result.IsSuccess, Is.True);
		Assert.That(result.Value!.OrderId, Is.EqualTo("order_1"));
		Assert.That(result.Value.OrderAmount, Is.EqualTo(12.5m));
		Assert.That(result.Value.PaymentSessionId, Is.EqualTo("session_1"));
	}

	[Test]
	public async Task ReturnsTheErrorOfAFailedCall()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.NotFound,
			"{\"message\":\"order_id was not found\",\"code\":\"order_not_found\",\"type\":\"invalid_request_error\",\"help\":\"\"}"));

		var result = await stub.Client().Orders.GetAsync("order_1");

		Assert.That(result.IsSuccess, Is.False);
		Assert.That(result.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
		Assert.That(result.Error!.Code, Is.EqualTo("order_not_found"));
		Assert.That(result.Error.Message, Is.EqualTo("order_id was not found"));
		Assert.That(result.Error.Type, Is.EqualTo("invalid_request_error"));
		Assert.That(result.Error.Help, Is.Null);
	}

	[Test]
	public async Task KeepsTheBodyOfAnUnreadableError()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.BadGateway, "gateway down"));

		var result = await stub.Client().Orders.GetAsync("order_1");

		Assert.That(result.Error!.Message, Is.EqualTo("gateway down"));
	}

	[Test]
	public void RequiresBothCredentials()
	{
		Assert.Throws<ArgumentException>(() => CashfreeApiClient.Create("", "secret"));
		Assert.Throws<ArgumentException>(() => CashfreeApiClient.Create("id", " "));
	}
}
