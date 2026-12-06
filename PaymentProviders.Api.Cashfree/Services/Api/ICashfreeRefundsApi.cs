using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cashfree.Models;
using Refit;

namespace PaymentProviders.Api.Cashfree.Services.Api;

internal interface ICashfreeRefundsApi
{
    [Get("/orders/{orderId}/refunds")]
    Task<ApiResponse<List<RefundEntity>>> List(string orderId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/orders/{orderId}/refunds")]
    Task<ApiResponse<RefundEntity>> Create(string orderId, [Body] OrderCreateRefundRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/orders/{orderId}/refunds/{refundId}")]
    Task<ApiResponse<RefundEntity>> Get(string orderId, string refundId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/orders/{orderId}/refunds/{refundId}")]
    Task<ApiResponse<RefundEntity>> Update(string orderId, string refundId, [Body] OrderUpdateRefundRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
