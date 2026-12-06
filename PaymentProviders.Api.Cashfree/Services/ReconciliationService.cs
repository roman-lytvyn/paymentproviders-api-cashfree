using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cashfree.Models;
using PaymentProviders.Api.Cashfree.Transport;

namespace PaymentProviders.Api.Cashfree.Services;

public sealed partial class ReconciliationService
{
    private readonly CashfreeTransport _transport;

    internal ReconciliationService(CashfreeTransport transport) => _transport = transport;

    /// <summary>PG Reconciliation. - Use this API to get the payment gateway reconciliation details with date range. - It will have events for your payment account</summary>
    public Task<CashfreeResponse<ReconEntity>> FetchAsync(FetchReconRequest request, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ReconciliationApi.Fetch(request, _transport.Headers(requestOptions), cancellationToken));
}
