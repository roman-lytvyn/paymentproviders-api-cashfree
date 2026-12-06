using PaymentProviders.Api.Cashfree.Services;
using PaymentProviders.Api.Cashfree.Transport;

namespace PaymentProviders.Api.Cashfree;

public sealed partial class CashfreeApiClient
{
    public CustomersService Customers { get; private set; } = null!;

    public DisputesService Disputes { get; private set; } = null!;

    public SplitsService Splits { get; private set; } = null!;

    public VendorsService Vendors { get; private set; } = null!;

    public EligibilityService Eligibility { get; private set; } = null!;

    public OffersService Offers { get; private set; } = null!;

    public OrdersService Orders { get; private set; } = null!;

    public ReconciliationService Reconciliation { get; private set; } = null!;

    public PaymentLinksService PaymentLinks { get; private set; } = null!;

    public PaymentsService Payments { get; private set; } = null!;

    public RefundsService Refunds { get; private set; } = null!;

    public SettlementsService Settlements { get; private set; } = null!;

    public SimulationService Simulation { get; private set; } = null!;

    public InstrumentsService Instruments { get; private set; } = null!;

    public UtilitiesService Utilities { get; private set; } = null!;

    private void CreateServices(CashfreeTransport transport)
    {
        Customers = new CustomersService(transport);
        Disputes = new DisputesService(transport);
        Splits = new SplitsService(transport);
        Vendors = new VendorsService(transport);
        Eligibility = new EligibilityService(transport);
        Offers = new OffersService(transport);
        Orders = new OrdersService(transport);
        Reconciliation = new ReconciliationService(transport);
        PaymentLinks = new PaymentLinksService(transport);
        Payments = new PaymentsService(transport);
        Refunds = new RefundsService(transport);
        Settlements = new SettlementsService(transport);
        Simulation = new SimulationService(transport);
        Instruments = new InstrumentsService(transport);
        Utilities = new UtilitiesService(transport);
    }
}
