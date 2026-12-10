namespace PaymentProviders.Api.Cashfree.IntegrationTests;

public class AccountTests : TestsBase
{
	[Test]
	public async Task Customer_CanBeCreated()
	{
		var customer = OkOrSkip(await Api.Customers.CreateAsync(new CreateCustomerRequest
		{
			CustomerName = "Jane Doe",
			CustomerEmail = "jane.doe@example.com",
			CustomerPhone = "9999999999"
		}), "creating customers");
		Assert.That(customer.CustomerUid, Is.Not.Empty);
	}

	[Test]
	public async Task CardBin_IsResolved()
	{
		var bin = OkOrSkip(await Api.Utilities.GetCardBinAsync(new GetCardBinRequest { CardNumber = "411111" }), "card BIN lookup");
		Assert.That(bin, Is.Not.Null);
	}

	[Test]
	public async Task Offer_CanBeCreatedAndRead()
	{
		var created = OkOrSkip(await Api.Offers.CreateAsync(new CreateOfferRequest
		{
			OfferMeta = new OfferMeta
			{
				OfferTitle = "Integration test offer",
				OfferDescription = "Integration test offer",
				OfferCode = Unique("OFF").Replace("-", "").ToUpperInvariant()[..12],
				OfferStartTime = DateTime.UtcNow.AddMinutes(5).ToString("yyyy-MM-ddTHH:mm:ssZ"),
				OfferEndTime = DateTime.UtcNow.AddDays(1).ToString("yyyy-MM-ddTHH:mm:ssZ")
			},
			OfferTnc = new OfferTnc { OfferTncType = "text", OfferTncValue = "Test" },
			OfferDetails = new OfferDetails { OfferType = "DISCOUNT_AND_CASHBACK", DiscountDetails = new DiscountDetails { DiscountType = "flat", DiscountValue = 1m, MaxDiscountAmount = 1m } },
			OfferValidations = new OfferValidations
			{
				MinAmount = 10,
				MaxAllowed = 100,
				PaymentMethod = new OfferValidationsResponsePaymentMethod { Upi = new Dictionary<string, dynamic> { ["type"] = "upi" } }
			}
		}), "creating offers");
		Assert.That(Ok(await Api.Offers.GetAsync(created.OfferId!)).OfferId, Is.EqualTo(created.OfferId));
	}

	[Test]
	public async Task EligibleOffersAndMethods_AreListed()
	{
		var order = await CreateOrderAsync();
		Ok(await Api.Eligibility.FetchOffersAsync(new EligibilityFetchOffersRequest { Queries = new OfferQueries { OrderId = order.OrderId, Amount = 10.5m } }));
		Ok(await Api.Eligibility.FetchPaymentMethodsAsync(new EligibilityFetchPaymentMethodsRequest { Queries = new PaymentMethodsQueries { OrderId = order.OrderId, Amount = 10.5m } }));
	}

	[Test]
	public async Task OptionalEligibilityProducts_AreListedWhenEnabled()
	{
		var order = await CreateOrderAsync();
		OkOrSkip(await Api.Eligibility.FetchCardlessEmiAsync(new EligibilityFetchCardlessEMIRequest { Queries = new CardlessEMIQueries { OrderId = order.OrderId, Amount = 10.5m } }), "cardless EMI");
		OkOrSkip(await Api.Eligibility.FetchPaylaterAsync(new EligibilityFetchPaylaterRequest { Queries = new CardlessEMIQueries { OrderId = order.OrderId, Amount = 10.5m } }), "pay later");
	}
}
