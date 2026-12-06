using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cashfree.Models;
using Refit;

namespace PaymentProviders.Api.Cashfree.Services.Api;

internal interface ICashfreePaymentLinksApi
{
    [Post("/links/{linkId}/cancel")]
    Task<ApiResponse<LinkEntity>> Cancel(string linkId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/links")]
    Task<ApiResponse<LinkEntity>> Create([Body] CreateLinkRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/links/{linkId}")]
    Task<ApiResponse<LinkEntity>> Get(string linkId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/links/{linkId}/orders")]
    Task<ApiResponse<List<PaymentLinkOrderEntity>>> ListOrders(string linkId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
