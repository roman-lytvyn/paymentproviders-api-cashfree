namespace PaymentProviders.Api.Cashfree.IntegrationTests;

public class ReportsTests : TestsBase
{
	private static string Day(int daysAgo) => DateTime.UtcNow.AddDays(-daysAgo).ToString("yyyy-MM-ddTHH:mm:ssZ");

	[Test]
	public async Task Reconciliation_IsListed()
	{
		OkOrSkip(await Api.Reconciliation.FetchAsync(new FetchReconRequest
		{
			Pagination = new FetchReconRequestPagination { Limit = 10 },
			Filters = new FetchReconRequestFilters { StartDate = Day(2), EndDate = Day(0) }
		}), "reconciliation");
	}

	[Test]
	public async Task Settlements_AreListed()
	{
		OkOrSkip(await Api.Settlements.ListAsync(new FetchSettlementsRequest
		{
			Pagination = new FetchSettlementsRequestPagination { Limit = 10 },
			Filters = new FetchSettlementsRequestFilters { StartDate = Day(2), EndDate = Day(0) }
		}), "settlements");
		OkOrSkip(await Api.Settlements.ListReconciliationAsync(new SettlementFetchReconRequest
		{
			Pagination = new FetchSettlementsRequestPagination { Limit = 10 },
			Filters = new SettlementFetchReconRequestFilters { StartDate = Day(2), EndDate = Day(0) }
		}), "settlement reconciliation");
	}

	[Test]
	public async Task SettlementsOfAnOrder_AreRead()
	{
		var order = await CreateOrderAsync();
		OkOrSkip(await Api.Settlements.GetByOrderAsync(order.OrderId!), "order settlements");
	}
}
