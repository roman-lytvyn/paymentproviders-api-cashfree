using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cashfree.Models;
using PaymentProviders.Api.Cashfree.Transport;

namespace PaymentProviders.Api.Cashfree.Services;

public sealed partial class SettlementsService
{
    private readonly CashfreeTransport _transport;

    internal SettlementsService(CashfreeTransport transport) => _transport = transport;

    /// <summary>Get All Settlements. Use this API to get all settlement details by specifying the settlement ID, settlement UTR, settlement status or date range. Returns settlements of all statuses including SUCCESS, PENDING, PENDING_WITH_CASHFREE, PENDING_WITH_BANK and FAILED.</summary>
    public Task<CashfreeResponse<GetAllSettlementsResponse>> ListAsync(FetchSettlementsRequest request, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SettlementsApi.List(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Settlement Reconciliation. - Use this API to get settlement reconciliation details using Settlement ID, settlement UTR or date range. - This API will return events for the settlement IDs you want</summary>
    public Task<CashfreeResponse<SettlementReconEntity>> ListReconciliationAsync(SettlementFetchReconRequest request, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SettlementsApi.ListReconciliation(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get Settlements by Order ID. Use this API to view the latest linked settlement details for a particular order, including pending and failed settlements.</summary>
    public Task<CashfreeResponse<OrderSettlementEntity>> GetByOrderAsync(string orderId, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SettlementsApi.GetByOrder(orderId, _transport.Headers(requestOptions), cancellationToken));
}
