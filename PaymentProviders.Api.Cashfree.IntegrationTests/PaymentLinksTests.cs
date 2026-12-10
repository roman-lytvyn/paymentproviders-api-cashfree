namespace PaymentProviders.Api.Cashfree.IntegrationTests;

public class PaymentLinksTests : TestsBase
{
	[Test]
	public async Task Link_CanBeCreatedReadAndCancelled()
	{
		var link = Ok(await Api.PaymentLinks.CreateAsync(new CreateLinkRequest
		{
			LinkId = Unique("link"),
			LinkAmount = 10.5m,
			LinkCurrency = "INR",
			LinkPurpose = "integration test",
			CustomerDetails = new LinkCustomerDetailsEntity { CustomerName = "Jane Doe", CustomerPhone = "9999999999", CustomerEmail = "jane.doe@example.com" }
		}));
		Assert.That(link.LinkUrl, Is.Not.Empty);

		Assert.That(Ok(await Api.PaymentLinks.GetAsync(link.LinkId!)).LinkId, Is.EqualTo(link.LinkId));
		Ok(await Api.PaymentLinks.ListOrdersAsync(link.LinkId!));
		Assert.That(Ok(await Api.PaymentLinks.CancelAsync(link.LinkId!)).LinkStatus, Is.EqualTo("CANCELLED"));
	}

	[Test]
	public async Task LinkThatDoesNotExist_IsRefused()
	{
		Refused(await Api.PaymentLinks.GetAsync(Unique("missing")));
	}
}
