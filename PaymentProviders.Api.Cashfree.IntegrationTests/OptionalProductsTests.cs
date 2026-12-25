namespace PaymentProviders.Api.Cashfree.IntegrationTests;

/// <summary>
/// Products that need to be activated on the merchant account. The calls are made so that an account which has
/// them is covered; without them Cashfree refuses, and the endpoints are listed in <see cref="SandboxLimits"/>.
/// </summary>
public class OptionalProductsTests : TestsBase
{
	[Test]
	public async Task Disputes_AreListedForAnOrderAndAPayment()
	{
		var order = await CreateOrderAsync();
		var started = await PayWithUpiAsync(order, SuccessfulUpi);
		OkOrSkip(await Api.Disputes.ListByOrderAsync(order.OrderId!), "disputes");
		OkOrSkip(await Api.Disputes.ListByPaymentAsync(started.CfPaymentId!), "disputes");
	}

	[Test]
	public async Task SavedInstruments_AreListed()
	{
		var customer = OkOrSkip(await Api.Customers.CreateAsync(new CreateCustomerRequest { CustomerName = "Jane Doe", CustomerEmail = "jane.doe@example.com", CustomerPhone = "9999999999" }), "customers");
		OkOrSkip(await Api.Instruments.ListAsync(customer.CustomerUid!, "card"), "saved instruments");
	}

	[Test]
	public async Task VendorBalanceCharges_AreRead()
	{
		OkOrSkip(await Api.Vendors.GetBalanceTransferChargesAsync("100", "INSTANT"), "Easy Split");
	}

	[Test]
	public async Task StaticSplit_IsRefusedWithoutVendors()
	{
		OkOrSkip(await Api.Splits.StaticSplitAsync(new StaticSplitRequest()), "Easy Split");
	}
}
