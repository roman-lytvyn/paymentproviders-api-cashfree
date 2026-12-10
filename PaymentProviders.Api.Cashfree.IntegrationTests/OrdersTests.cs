namespace PaymentProviders.Api.Cashfree.IntegrationTests;

public class OrdersTests : TestsBase
{
	[Test]
	public async Task Order_CanBeCreatedReadAndTerminated()
	{
		var order = await CreateOrderAsync();
		Assert.That(order.PaymentSessionId, Is.Not.Empty);
		Assert.That(order.OrderStatus, Is.EqualTo("ACTIVE"));

		var read = Ok(await Api.Orders.GetAsync(order.OrderId!));
		Assert.That(read.CfOrderId, Is.EqualTo(order.CfOrderId));

		var terminated = Ok(await Api.Orders.TerminateAsync(order.OrderId!, new TerminateOrderRequest { OrderStatus = "TERMINATED" }));
		Assert.That(terminated.OrderStatus, Is.EqualTo("TERMINATED"));
	}

	[Test]
	public async Task OrderThatDoesNotExist_IsRefused()
	{
		Refused(await Api.Orders.GetAsync(Unique("missing")));
	}

	[Test]
	public async Task OrderWithoutAmount_IsRefused()
	{
		Refused(await Api.Orders.CreateAsync(new CreateOrderRequest { OrderId = Unique("bad"), OrderCurrency = "INR" }));
	}

	[Test]
	public async Task ExtendedData_CanBeReadAndUpdated()
	{
		var order = await CreateOrderAsync();
		OkOrSkip(await Api.Orders.GetExtendedDataAsync(order.OrderId!), "extended order data");
		OkOrSkip(await Api.Orders.UpdateExtendedDataAsync(order.OrderId!, new UpdateOrderExtendedRequest
		{
			ShipmentDetails = new List<ShipmentDetails> { new() { TrackingCompany = "Test Carrier", TrackingNumbers = new List<string> { "TRACK-1" } } }
		}), "extended order data");
	}
}
