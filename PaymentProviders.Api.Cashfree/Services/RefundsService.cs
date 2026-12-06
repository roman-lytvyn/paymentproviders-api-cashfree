using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cashfree.Models;
using PaymentProviders.Api.Cashfree.Transport;

namespace PaymentProviders.Api.Cashfree.Services;

public sealed partial class RefundsService
{
    private readonly CashfreeTransport _transport;

    internal RefundsService(CashfreeTransport transport) => _transport = transport;

    /// <summary>Get All Refunds for an Order. Use this API to fetch all refunds processed against an order.</summary>
    public Task<CashfreeResponse<List<RefundEntity>>> ListAsync(string orderId, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RefundsApi.List(orderId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create Refund. Use this API to initiate refunds. You can initiate refunds only within six months of the original successful transaction's date and time.</summary>
    public Task<CashfreeResponse<RefundEntity>> CreateAsync(string orderId, OrderCreateRefundRequest request, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RefundsApi.Create(orderId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get Refund. Use this API to fetch a specific refund processed on your Cashfree Account.</summary>
    public Task<CashfreeResponse<RefundEntity>> GetAsync(string orderId, string refundId, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RefundsApi.Get(orderId, refundId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update Refund. Use this API to Update refunds.</summary>
    public Task<CashfreeResponse<RefundEntity>> UpdateAsync(string orderId, string refundId, OrderUpdateRefundRequest request, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RefundsApi.Update(orderId, refundId, request, _transport.Headers(requestOptions), cancellationToken));
}
