using System;
using System.Net.Http;
using PaymentProviders.Api.Cashfree.Services.Api;
using Refit;

namespace PaymentProviders.Api.Cashfree.Transport;

internal sealed partial class CashfreeTransport
{
    internal ICashfreeCustomersApi CustomersApi { get; private set; } = null!;
    internal ICashfreeDisputesApi DisputesApi { get; private set; } = null!;
    internal ICashfreeSplitsApi SplitsApi { get; private set; } = null!;
    internal ICashfreeVendorsApi VendorsApi { get; private set; } = null!;
    internal ICashfreeEligibilityApi EligibilityApi { get; private set; } = null!;
    internal ICashfreeOffersApi OffersApi { get; private set; } = null!;
    internal ICashfreeOrdersApi OrdersApi { get; private set; } = null!;
    internal ICashfreeReconciliationApi ReconciliationApi { get; private set; } = null!;
    internal ICashfreePaymentLinksApi PaymentLinksApi { get; private set; } = null!;
    internal ICashfreePaymentsApi PaymentsApi { get; private set; } = null!;
    internal ICashfreeRefundsApi RefundsApi { get; private set; } = null!;
    internal ICashfreeSettlementsApi SettlementsApi { get; private set; } = null!;
    internal ICashfreeSimulationApi SimulationApi { get; private set; } = null!;
    internal ICashfreeInstrumentsApi InstrumentsApi { get; private set; } = null!;
    internal ICashfreeUtilitiesApi UtilitiesApi { get; private set; } = null!;

    private void CreateApis(Func<string, HttpClient> client, RefitSettings refitSettings)
    {
        CustomersApi = RestService.For<ICashfreeCustomersApi>(client("default"), refitSettings);
        DisputesApi = RestService.For<ICashfreeDisputesApi>(client("default"), refitSettings);
        SplitsApi = RestService.For<ICashfreeSplitsApi>(client("default"), refitSettings);
        VendorsApi = RestService.For<ICashfreeVendorsApi>(client("default"), refitSettings);
        EligibilityApi = RestService.For<ICashfreeEligibilityApi>(client("default"), refitSettings);
        OffersApi = RestService.For<ICashfreeOffersApi>(client("default"), refitSettings);
        OrdersApi = RestService.For<ICashfreeOrdersApi>(client("default"), refitSettings);
        ReconciliationApi = RestService.For<ICashfreeReconciliationApi>(client("default"), refitSettings);
        PaymentLinksApi = RestService.For<ICashfreePaymentLinksApi>(client("default"), refitSettings);
        PaymentsApi = RestService.For<ICashfreePaymentsApi>(client("default"), refitSettings);
        RefundsApi = RestService.For<ICashfreeRefundsApi>(client("default"), refitSettings);
        SettlementsApi = RestService.For<ICashfreeSettlementsApi>(client("default"), refitSettings);
        SimulationApi = RestService.For<ICashfreeSimulationApi>(client("default"), refitSettings);
        InstrumentsApi = RestService.For<ICashfreeInstrumentsApi>(client("default"), refitSettings);
        UtilitiesApi = RestService.For<ICashfreeUtilitiesApi>(client("default"), refitSettings);
    }
}
