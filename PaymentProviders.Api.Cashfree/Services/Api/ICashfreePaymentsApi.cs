using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cashfree.Models;
using Refit;

namespace PaymentProviders.Api.Cashfree.Services.Api;

internal interface ICashfreePaymentsApi
{
    [Post("/orders/{orderId}/authorization")]
    Task<ApiResponse<PaymentEntity>> Authorize(string orderId, [Body] AuthorizeOrderRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/orders/pay/authenticate/{cfPaymentId}")]
    Task<ApiResponse<OrderAuthenticateEntity>> Authenticate(string cfPaymentId, [Body] OrderAuthenticatePaymentRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/orders/{orderId}/payments/{cfPaymentId}")]
    Task<ApiResponse<PaymentEntity>> Get(string orderId, string cfPaymentId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/orders/{orderId}/payments")]
    Task<ApiResponse<List<PaymentEntity>>> List(string orderId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/orders/sessions")]
    Task<ApiResponse<PayOrderEntity>> Pay([Body] PayOrderRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/orders/sessions/authorize")]
    Task<ApiResponse<PaymentEntity>> PayAuthorizeOnly([Body] PayOrderAuthorizeOnlyRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
