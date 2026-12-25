using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cashfree.Models;
using PaymentProviders.Api.Cashfree.Transport;

namespace PaymentProviders.Api.Cashfree.Services;

public sealed partial class PaymentLinksService
{
    private readonly CashfreeTransport _transport;

    internal PaymentLinksService(CashfreeTransport transport) => _transport = transport;

    /// <summary>Cancel Payment Link. Use this API to cancel a payment link. No further payments can be done against a cancelled link. Only a link in ACTIVE status can be cancelled.</summary>
    public Task<CashfreeResponse<LinkEntity>> CancelAsync(string linkId, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentLinksApi.Cancel(linkId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create Payment Link. Use this API to create a new payment link. The created payment link url will be available in the API response parameter link_url.</summary>
    public Task<CashfreeResponse<LinkEntity>> CreateAsync(CreateLinkRequest request, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentLinksApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Fetch Payment Link Details. Use this API to view all details and status of a payment link.</summary>
    public Task<CashfreeResponse<LinkEntity>> GetAsync(string linkId, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentLinksApi.Get(linkId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get Orders for a Payment Link. Use this API to view all order details for a payment link.</summary>
    public Task<CashfreeResponse<List<PaymentLinkOrderEntity>>> ListOrdersAsync(string linkId, PaymentLinksListOrdersOptions? options = null, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentLinksApi.ListOrders(linkId, CashfreeQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
