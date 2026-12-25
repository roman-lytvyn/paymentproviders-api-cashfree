using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cashfree.Models;
using Refit;

namespace PaymentProviders.Api.Cashfree.Services.Api;

internal interface ICashfreeOrdersApi
{
    [Post("/orders")]
    Task<ApiResponse<OrderEntity>> Create([Body] CreateOrderRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/orders/{orderId}")]
    Task<ApiResponse<OrderEntity>> Get(string orderId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/orders/{orderId}")]
    Task<ApiResponse<OrderEntity>> Terminate(string orderId, [Body] TerminateOrderRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/orders/{orderId}/extended")]
    Task<ApiResponse<OrderExtendedDataEntity>> GetExtendedData(string orderId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/orders/{orderId}/extended")]
    Task<ApiResponse<UpdateOrderExtendedDataEntity>> UpdateExtendedData(string orderId, [Body] UpdateOrderExtendedRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
