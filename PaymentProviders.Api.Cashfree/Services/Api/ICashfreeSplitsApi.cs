using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cashfree.Models;
using Refit;

namespace PaymentProviders.Api.Cashfree.Services.Api;

internal interface ICashfreeSplitsApi
{
    [Post("/easy-split/orders/{orderId}/split")]
    Task<ApiResponse<SplitAfterPaymentResponse>> SplitAfterPayment(string orderId, [Body] SplitAfterPaymentRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/easy-split/static-split")]
    Task<ApiResponse<StaticSplitResponse>> StaticSplit([Body] StaticSplitRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/easy-split/orders/{orderId}")]
    Task<ApiResponse<SplitOrderReconSuccessResponse>> GetOrder(string orderId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/split/order/vendor/recon")]
    Task<ApiResponse<ESOrderReconResponse>> ReconcileOrders([Body] ESOrderReconRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
