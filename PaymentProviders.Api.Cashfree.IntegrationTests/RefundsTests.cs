namespace PaymentProviders.Api.Cashfree.IntegrationTests;

public class RefundsTests : TestsBase
{
	[Test]
	public async Task PaidOrder_CanBeRefunded()
	{
		var order = await CreateOrderAsync();
		await PayWithUpiAsync(order, SuccessfulUpi);
		await SettledPaymentAsync(order.OrderId!);

		var refund = Ok(await Api.Refunds.CreateAsync(order.OrderId!, new OrderCreateRefundRequest
		{
			RefundId = Unique("refund"),
			RefundAmount = 1m,
			RefundNote = "integration test"
		}));
		Assert.That(refund.RefundAmount, Is.EqualTo(1m));

		var read = Ok(await Api.Refunds.GetAsync(order.OrderId!, refund.RefundId!));
		Assert.That(read.CfRefundId, Is.EqualTo(refund.CfRefundId));
		Assert.That(Ok(await Api.Refunds.ListAsync(order.OrderId!)).Select(item => item.RefundId), Contains.Item(refund.RefundId));
	}

	[Test]
	public async Task RefundOfAnUnpaidOrder_IsRefused()
	{
		var order = await CreateOrderAsync();
		Refused(await Api.Refunds.CreateAsync(order.OrderId!, new OrderCreateRefundRequest { RefundId = Unique("refund"), RefundAmount = 1m }));
	}

	[Test]
	public async Task RefundStatus_CanBeUpdated()
	{
		var order = await CreateOrderAsync();
		await PayWithUpiAsync(order, SuccessfulUpi);
		await SettledPaymentAsync(order.OrderId!);
		var refund = Ok(await Api.Refunds.CreateAsync(order.OrderId!, new OrderCreateRefundRequest { RefundId = Unique("refund"), RefundAmount = 1m }));

		OkOrSkip(await Api.Refunds.UpdateAsync(order.OrderId!, refund.RefundId!, new OrderUpdateRefundRequest { RefundStatus = "CANCELLED", Remarks = "integration test" }),
			"updating a refund");
	}
}
