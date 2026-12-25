using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cashfree.Models;
using PaymentProviders.Api.Cashfree.Transport;

namespace PaymentProviders.Api.Cashfree.Services;

public sealed partial class DisputesService
{
    private readonly CashfreeTransport _transport;

    internal DisputesService(CashfreeTransport transport) => _transport = transport;

    /// <summary>Accept Dispute by Dispute ID. Use this API to get accept the Dispute by specifying the Dispute ID.</summary>
    public Task<CashfreeResponse<DisputesEntityMerchantAccepted>> AcceptAsync(string disputeId, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.Accept(disputeId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get Disputes by Dispute ID. Use this API to get Dispute details by specifying the Dispute ID.</summary>
    public Task<CashfreeResponse<DisputesEntity>> GetAsync(string disputeId, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.Get(disputeId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get Disputes by Order ID. Use this API to get all Dispute details by specifying the Order ID.</summary>
    public Task<CashfreeResponse<List<DisputesEntity>>> ListByOrderAsync(string orderId, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.ListByOrder(orderId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get Disputes by Payment ID. Use this API to get all Dispute details by specifying the Payment ID.</summary>
    public Task<CashfreeResponse<List<DisputesEntity>>> ListByPaymentAsync(string cfPaymentId, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.ListByPayment(cfPaymentId, _transport.Headers(requestOptions), cancellationToken));
}
