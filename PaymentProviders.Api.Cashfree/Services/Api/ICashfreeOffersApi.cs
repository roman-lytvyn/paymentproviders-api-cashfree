using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cashfree.Models;
using Refit;

namespace PaymentProviders.Api.Cashfree.Services.Api;

internal interface ICashfreeOffersApi
{
    [Post("/offers")]
    Task<ApiResponse<OfferEntity>> Create([Body] CreateOfferRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/offers/{offerId}")]
    Task<ApiResponse<OfferEntity>> Get(string offerId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
