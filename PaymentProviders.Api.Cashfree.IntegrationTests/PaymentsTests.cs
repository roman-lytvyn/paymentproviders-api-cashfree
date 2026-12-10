namespace PaymentProviders.Api.Cashfree.IntegrationTests;

public class PaymentsTests : TestsBase
{
	[Test]
	public async Task UpiPayment_Succeeds_AndCanBeReadBack()
	{
		var order = await CreateOrderAsync();
		var started = await PayWithUpiAsync(order, SuccessfulUpi);
		Assert.That(started.CfPaymentId, Is.Not.Empty);

		var payment = await SettledPaymentAsync(order.OrderId!);
		Assert.That(payment.PaymentStatus, Is.EqualTo("SUCCESS"));

		var read = Ok(await Api.Payments.GetAsync(order.OrderId!, payment.CfPaymentId!));
		Assert.That(read.PaymentAmount, Is.EqualTo(order.OrderAmount));
		Assert.That(Ok(await Api.Orders.GetAsync(order.OrderId!)).OrderStatus, Is.EqualTo("PAID"));
	}

	[Test]
	public async Task UpiPayment_Fails_ForTheFailingTestUpi()
	{
		var order = await CreateOrderAsync();
		await PayWithUpiAsync(order, FailingUpi);

		var payment = await SettledPaymentAsync(order.OrderId!);
		Assert.That(payment.PaymentStatus, Is.EqualTo("FAILED"));
	}

	[Test]
	public async Task PaymentThatDoesNotExist_IsRefused()
	{
		var order = await CreateOrderAsync();
		Refused(await Api.Payments.GetAsync(order.OrderId!, "1"));
	}

	[Test]
	public async Task PaymentWithoutSession_IsRefused()
	{
		Refused(await Api.Payments.PayAsync(new PayOrderRequest { PaymentSessionId = "session_invalid" }));
	}
}
