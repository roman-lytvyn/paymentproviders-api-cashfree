using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cashfree.Models;
using PaymentProviders.Api.Cashfree.Transport;

namespace PaymentProviders.Api.Cashfree.Services;

public sealed partial class OffersService
{
    private readonly CashfreeTransport _transport;

    internal OffersService(CashfreeTransport transport) => _transport = transport;

    /// <summary>Create Offer. Use this API to create offers with Cashfree from your backend.</summary>
    public Task<CashfreeResponse<OfferEntity>> CreateAsync(CreateOfferRequest request, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OffersApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get Offer by ID. Use this API to get offer by offer_id.</summary>
    public Task<CashfreeResponse<OfferEntity>> GetAsync(string offerId, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OffersApi.Get(offerId, _transport.Headers(requestOptions), cancellationToken));
}
