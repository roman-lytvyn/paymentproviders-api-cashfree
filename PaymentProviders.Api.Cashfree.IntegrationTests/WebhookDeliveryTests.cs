using Newtonsoft.Json;
using PaymentProviders.Api.Cashfree.Webhooks;

namespace PaymentProviders.Api.Cashfree.IntegrationTests;

/// <summary>
/// Real webhooks Cashfree sends to the <c>notify_url</c> of an order. Skipped when no inbox is configured, see
/// <see cref="WebhookInbox"/>. Every delivery is checked against its signature as well as parsed.
/// </summary>
public class WebhookDeliveryTests : TestsBase
{
	private static readonly TimeSpan Delivery = TimeSpan.FromMinutes(5);

	private static void RequireInbox()
	{
		if (!WebhookInbox.IsConfigured)
			Assert.Ignore("Set WEBHOOK_INBOX_URL and WEBHOOK_INBOX_TOKEN to receive real deliveries.");
	}

	private static async Task<CashfreeWebhookEvent> ReceiveAsync(WebhookInbox inbox, string type, string orderId)
	{
		var delivery = await inbox.WaitForAsync(candidate =>
		{
			try
			{
				var received = CashfreeWebhookVerifier.Parse(candidate.Text);
				return received.Type == type && received.Data?.Order?.OrderId == orderId;
			}
			catch (JsonException)
			{
				return false;
			}
		}, Delivery, $"{type} of order {orderId}");

		var verifier = new CashfreeWebhookVerifier(SandboxConfig.ClientSecret!);
		Assert.That(verifier.Verify(delivery.Header("x-webhook-signature"), delivery.Header("x-webhook-timestamp"), delivery.Text), Is.True,
			"The signature of the delivery does not match.");
		WebhookLimits.Received.Add(type);
		return CashfreeWebhookVerifier.Parse(delivery.Text);
	}

	[Test]
	public async Task SuccessfulPayment_SendsPaymentSuccess()
	{
		RequireInbox();
		await using var inbox = await WebhookInbox.ConnectAsync("cashfree");
		var order = await CreateOrderAsync(inbox.Url);
		await PayWithUpiAsync(order, SuccessfulUpi);

		var received = await ReceiveAsync(inbox, CashfreeWebhookEventTypes.PaymentSuccess, order.OrderId!);

		Assert.That(received.Data!.Payment!.PaymentStatus, Is.EqualTo("SUCCESS"));
		Assert.That(received.Data.Order!.OrderAmount, Is.EqualTo(order.OrderAmount));
	}

	[Test]
	public async Task FailedPayment_SendsPaymentFailed()
	{
		RequireInbox();
		await using var inbox = await WebhookInbox.ConnectAsync("cashfree");
		var order = await CreateOrderAsync(inbox.Url);
		await PayWithUpiAsync(order, FailingUpi);

		var received = await ReceiveAsync(inbox, CashfreeWebhookEventTypes.PaymentFailed, order.OrderId!);

		Assert.That(received.Data!.Payment!.PaymentStatus, Is.EqualTo("FAILED"));
	}

	[Test]
	public async Task DroppedPayment_SendsPaymentUserDropped()
	{
		RequireInbox();
		await using var inbox = await WebhookInbox.ConnectAsync("cashfree");
		var order = await CreateOrderAsync(inbox.Url);
		var started = await PayWithUpiAsync(order, SuccessfulUpi);
		OkOrSkip(await Api.Simulation.SimulatePaymentAsync(new SimulateRequest
		{
			Entity = SimulateRequestEntity.Payments,
			EntityId = started.CfPaymentId,
			EntitySimulation = new EntitySimulationRequest { PaymentStatus = EntitySimulationRequestPaymentStatus.UserDropped }
		}), "payment simulation");

		var received = await ReceiveAsync(inbox, CashfreeWebhookEventTypes.PaymentUserDropped, order.OrderId!);

		Assert.That(received.Data!.Payment!.PaymentStatus, Is.EqualTo("USER_DROPPED"));
	}

	[Test]
	public async Task Refund_SendsRefundStatus()
	{
		RequireInbox();
		await using var inbox = await WebhookInbox.ConnectAsync("cashfree");
		var order = await CreateOrderAsync(inbox.Url);
		await PayWithUpiAsync(order, SuccessfulUpi);
		await SettledPaymentAsync(order.OrderId!);
		var refund = Ok(await Api.Refunds.CreateAsync(order.OrderId!, new OrderCreateRefundRequest { RefundId = Unique("refund"), RefundAmount = 1m }));

		var received = await ReceiveAsync(inbox, CashfreeWebhookEventTypes.RefundStatus, order.OrderId!);

		Assert.That(received.Data!.Refund!.RefundId, Is.EqualTo(refund.RefundId));
	}
}
