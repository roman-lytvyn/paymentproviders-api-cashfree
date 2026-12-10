using PaymentProviders.Api.Cashfree.Webhooks;

namespace PaymentProviders.Api.Cashfree.UnitTests;

public class WebhookTests
{
	private const string Body = "{\"type\":\"PAYMENT_SUCCESS_WEBHOOK\",\"data\":{}}";
	private const string Timestamp = "1700000000000";

	// Base64 of the HMAC-SHA256 of Timestamp + Body, keyed with "cs_1".
	private const string Signature = "kJYUpnsVkk+Q/mi17FM73ndbGALYf7x5i+mIZld9foQ=";

	private static CashfreeWebhookVerifier Verifier() => new("cs_1");

	[Test]
	public void AcceptsTheSignatureOfTimestampAndBody() =>
		Assert.That(Verifier().Verify(Signature, Timestamp, Body), Is.True);

	[Test]
	public void RejectsOtherSecretsTimestampsBodiesAndMissingParts()
	{
		Assert.That(new CashfreeWebhookVerifier("other").Verify(Signature, Timestamp, Body), Is.False);
		Assert.That(Verifier().Verify(Signature, "1700000000001", Body), Is.False);
		Assert.That(Verifier().Verify(Signature, Timestamp, Body + " "), Is.False);
		Assert.That(Verifier().Verify(null, Timestamp, Body), Is.False);
		Assert.That(Verifier().Verify(Signature, null, Body), Is.False);
	}

	[Test]
	public void ReadsAPaymentEvent()
	{
		var evt = Read("{\"type\":\"PAYMENT_SUCCESS_WEBHOOK\",\"event_time\":\"2025-01-08T10:05:00+05:30\",\"data\":{\"order\":{\"order_id\":\"order_1\",\"order_amount\":10.5,\"order_currency\":\"INR\"},\"payment\":{\"cf_payment_id\":\"77\",\"payment_status\":\"SUCCESS\"},\"customer_details\":{\"customer_id\":\"c1\"},\"payment_gateway_details\":{\"gateway_name\":\"CASHFREE\"},\"unknown_key\":1}}");

		Assert.That(evt.Type, Is.EqualTo(CashfreeWebhookEventTypes.PaymentSuccess));
		Assert.That(evt.EventTime, Is.EqualTo("2025-01-08T10:05:00+05:30"));
		Assert.That(evt.Data!.Order!.OrderId, Is.EqualTo("order_1"));
		Assert.That(evt.Data.Order.OrderAmount, Is.EqualTo(10.5m));
		Assert.That(evt.Data.Payment!.PaymentStatus, Is.EqualTo("SUCCESS"));
		Assert.That(evt.Data.CustomerDetails!.CustomerId, Is.EqualTo("c1"));
		Assert.That(evt.Data.PaymentGatewayDetails!.GatewayName, Is.EqualTo("CASHFREE"));
		Assert.That(evt.Data.Other!.ContainsKey("unknown_key"), Is.True);
	}

	[Test]
	public void ReadsARefundAndASettlementEvent()
	{
		var refund = Read("{\"type\":\"REFUND_STATUS_WEBHOOK\",\"data\":{\"refund\":{\"cf_refund_id\":\"5\",\"refund_status\":\"SUCCESS\"}}}");
		var settlement = Read("{\"type\":\"SETTLEMENT_SUCCESS\",\"data\":{\"settlement\":{\"cf_settlement_id\":\"9\",\"settlement_id\":9,\"settlement_amount\":3.5}}}");

		Assert.That(refund.Data!.Refund!.CfRefundId, Is.EqualTo("5"));
		Assert.That(settlement.Data!.Settlement!.SettlementAmount, Is.EqualTo(3.5m));
		Assert.That(settlement.Data.Settlement.SettlementId, Is.EqualTo(9));
	}

	[Test]
	public void ReadsAnEventWithoutData()
	{
		var evt = Read("{\"type\":\"SOMETHING_NEW\"}");

		Assert.That(evt.Type, Is.EqualTo("SOMETHING_NEW"));
		Assert.That(evt.Data, Is.Null);
	}

	private static CashfreeWebhookEvent Read(string body) => CashfreeWebhookVerifier.Parse(body);

	[Test]
	public void RequiresTheSecret() =>
		Assert.Throws<ArgumentException>(() => new CashfreeWebhookVerifier(" "));
}
