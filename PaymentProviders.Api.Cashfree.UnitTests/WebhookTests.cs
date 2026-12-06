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
	public void ReadsTheEvent()
	{
		var evt = CashfreeWebhookVerifier.Parse("{\"type\":\"PAYMENT_SUCCESS_WEBHOOK\",\"data\":{\"order\":{\"order_id\":\"order_1\"}}}");

		Assert.That(evt.Type, Is.EqualTo("PAYMENT_SUCCESS_WEBHOOK"));
		Assert.That(evt.Data!["order"]!.Value<string>("order_id"), Is.EqualTo("order_1"));
	}

	[Test]
	public void RequiresTheSecret() =>
		Assert.Throws<ArgumentException>(() => new CashfreeWebhookVerifier(" "));
}
