using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cashfree.Models;
using Refit;

namespace PaymentProviders.Api.Cashfree.Services.Api;

internal interface ICashfreeEligibilityApi
{
    [Post("/eligibility/cardlessemi")]
    Task<ApiResponse<List<EligibilityCardlessEMIEntity>>> FetchCardlessEmi([Body] EligibilityFetchCardlessEMIRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/eligibility/offers")]
    Task<ApiResponse<List<EligibilityOfferEntity>>> FetchOffers([Body] EligibilityFetchOffersRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/eligibility/paylater")]
    Task<ApiResponse<List<EligibilityPaylaterEntity>>> FetchPaylater([Body] EligibilityFetchPaylaterRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/eligibility/payment_methods")]
    Task<ApiResponse<List<EligibilityPaymentMethodsEntity>>> FetchPaymentMethods([Body] EligibilityFetchPaymentMethodsRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
