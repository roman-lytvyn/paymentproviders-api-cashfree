using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cashfree.Models;
using Refit;

namespace PaymentProviders.Api.Cashfree.Services.Api;

internal interface ICashfreeSettlementsApi
{
    [Post("/settlements")]
    Task<ApiResponse<GetAllSettlementsResponse>> List([Body] FetchSettlementsRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/settlement/recon")]
    Task<ApiResponse<SettlementReconEntity>> ListReconciliation([Body] SettlementFetchReconRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/orders/{orderId}/settlements")]
    Task<ApiResponse<OrderSettlementEntity>> GetByOrder(string orderId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
