using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cashfree.Models;
using PaymentProviders.Api.Cashfree.Transport;

namespace PaymentProviders.Api.Cashfree.Services;

public sealed partial class EligibilityService
{
    private readonly CashfreeTransport _transport;

    internal EligibilityService(CashfreeTransport transport) => _transport = transport;

    /// <summary>Get Eligible Cardless EMI Payment Methods for a customer on an order. Use this API to get eligible Cardless EMI Payment Methods available for a customer on an order basis their phone number.</summary>
    public Task<CashfreeResponse<List<EligibilityCardlessEMIEntity>>> FetchCardlessEmiAsync(EligibilityFetchCardlessEMIRequest request, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.EligibilityApi.FetchCardlessEmi(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get Eligible Offers for an Order. Use this API to get eligible offers for an order_id or order amount.</summary>
    public Task<CashfreeResponse<List<EligibilityOfferEntity>>> FetchOffersAsync(EligibilityFetchOffersRequest request, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.EligibilityApi.FetchOffers(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get Eligible Paylater for a customer on an order. Use this API to get eligible Paylater Payment Methods for a customer on an order.</summary>
    public Task<CashfreeResponse<List<EligibilityPaylaterEntity>>> FetchPaylaterAsync(EligibilityFetchPaylaterRequest request, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.EligibilityApi.FetchPaylater(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get eligible Payment Methods. Use this API to get eligible Payment Methods.</summary>
    public Task<CashfreeResponse<List<EligibilityPaymentMethodsEntity>>> FetchPaymentMethodsAsync(EligibilityFetchPaymentMethodsRequest request, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.EligibilityApi.FetchPaymentMethods(request, _transport.Headers(requestOptions), cancellationToken));
}
