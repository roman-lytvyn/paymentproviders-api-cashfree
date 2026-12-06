using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cashfree.Models;
using Refit;

namespace PaymentProviders.Api.Cashfree.Services.Api;

internal interface ICashfreeDisputesApi
{
    [Put("/disputes/{disputeId}/accept")]
    Task<ApiResponse<DisputesEntityMerchantAccepted>> Accept(string disputeId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/disputes/{disputeId}")]
    Task<ApiResponse<DisputesEntity>> Get(string disputeId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/orders/{orderId}/disputes")]
    Task<ApiResponse<List<DisputesEntity>>> ListByOrder(string orderId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/payments/{cfPaymentId}/disputes")]
    Task<ApiResponse<List<DisputesEntity>>> ListByPayment(string cfPaymentId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
