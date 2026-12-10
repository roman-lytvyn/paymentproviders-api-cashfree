namespace PaymentProviders.Api.Cashfree.IntegrationTests;

/// <summary>
/// Base of the integration tests, which call the Cashfree sandbox. They create orders, payments and refunds there, so
/// each one is skipped unless sandbox credentials are configured, see <see cref="SandboxConfig"/>.
/// </summary>
public abstract class TestsBase
{
	private static CashfreeApiClient? _client;

	[SetUp]
	public void RequireSandboxAccount()
	{
		if (!SandboxConfig.IsConfigured)
			Assert.Ignore("Set CASHFREE_CLIENT_ID and CASHFREE_CLIENT_SECRET (or CASHFREE_KEY_FILE) to run the Cashfree integration tests.");
	}

	/// <summary>A client for the sandbox whose requests are counted in the endpoint report.</summary>
	protected static CashfreeApiClient Api => _client ??= new CashfreeApiClient(
		new CashfreeApiSettings { ClientId = SandboxConfig.ClientId!, ClientSecret = SandboxConfig.ClientSecret!, Environment = CashfreeEnvironment.Sandbox, Timeout = TimeSpan.FromSeconds(60) },
		innerHandler: new EndpointRecorder());

	/// <summary>The status and error of a response, for assertion messages.</summary>
	protected static string Describe(CashfreeResponse response)
		=> $"{(int)response.StatusCode}: {response.Error}";

	/// <summary>Fails the test unless Cashfree accepted the call, and returns what it answered with.</summary>
	protected static T Ok<T>(CashfreeResponse<T> response)
	{
		Assert.That(response.IsSuccess, Is.True, Describe(response));
		Assert.That(response.Value, Is.Not.Null);
		return response.Value!;
	}

	/// <summary>
	/// Returns what Cashfree answered with, or skips the test when Cashfree refuses the call because the account
	/// has not got the feature the call belongs to.
	/// </summary>
	protected static T OkOrSkip<T>(CashfreeResponse<T> response, string feature)
	{
		if (!response.IsSuccess)
			Assert.Ignore($"The sandbox account does not offer {feature}. Cashfree answered {Describe(response)}");
		Assert.That(response.Value, Is.Not.Null);
		return response.Value!;
	}

	/// <summary>Fails the test unless Cashfree refused the call with an error.</summary>
	protected static void Refused(CashfreeResponse response)
	{
		Assert.That(response.IsSuccess, Is.False);
		Assert.That(response.Error, Is.Not.Null);
	}

	/// <summary>An identifier that no earlier run has used.</summary>
	protected static string Unique(string prefix) => $"{prefix}-{DateTime.UtcNow:yyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..6]}";

	/// <summary>The UPI ID the sandbox treats as a customer who pays.</summary>
	protected const string SuccessfulUpi = "testsuccess@gocash";

	/// <summary>The UPI ID the sandbox treats as a customer whose payment fails.</summary>
	protected const string FailingUpi = "testfailure@gocash";

	/// <summary>Creates an order for a small amount; its webhooks go to <paramref name="notifyUrl"/> when given.</summary>
	protected static async Task<OrderEntity> CreateOrderAsync(string? notifyUrl = null, decimal amount = 10.5m)
	{
		var created = await Api.Orders.CreateAsync(new CreateOrderRequest
		{
			OrderId = Unique("order"),
			OrderAmount = amount,
			OrderCurrency = "INR",
			CustomerDetails = new CustomerDetails { CustomerId = "customer-1", CustomerName = "Jane Doe", CustomerEmail = "jane.doe@example.com", CustomerPhone = "9999999999" },
			OrderMeta = new OrderMeta { ReturnUrl = "https://example.com/return", NotifyUrl = notifyUrl },
			OrderNote = "integration test"
		});
		return Ok(created);
	}

	/// <summary>Starts a UPI collect payment of the order with the given UPI ID.</summary>
	protected static async Task<PayOrderEntity> PayWithUpiAsync(OrderEntity order, string upiId)
	{
		var paid = await Api.Payments.PayAsync(new PayOrderRequest
		{
			PaymentSessionId = order.PaymentSessionId,
			PaymentMethod = new PayOrderRequestPaymentMethod { Upi = new Upi { Channel = "collect", UpiId = upiId } }
		});
		return Ok(paid);
	}

	/// <summary>Waits until the order has a payment that left the pending state.</summary>
	protected static async Task<PaymentEntity> SettledPaymentAsync(string orderId)
	{
		for (var attempt = 0; attempt < 30; attempt++)
		{
			var payments = Ok(await Api.Payments.ListAsync(orderId));
			var payment = payments.FirstOrDefault(candidate => candidate.PaymentStatus != "NOT_ATTEMPTED" && candidate.PaymentStatus != "PENDING");
			if (payment != null)
				return payment;
			await Task.Delay(TimeSpan.FromSeconds(2));
		}
		Assert.Fail($"The payment of order {orderId} did not settle in time.");
		return null!;
	}
}
