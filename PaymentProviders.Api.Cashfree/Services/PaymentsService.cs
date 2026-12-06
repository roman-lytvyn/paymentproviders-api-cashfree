using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cashfree.Models;
using PaymentProviders.Api.Cashfree.Transport;

namespace PaymentProviders.Api.Cashfree.Services;

public sealed partial class PaymentsService
{
    private readonly CashfreeTransport _transport;

    internal PaymentsService(CashfreeTransport transport) => _transport = transport;

    /// <summary>Preauthorisation. Use this API to capture or void a pre-authorised payment.</summary>
    public Task<CashfreeResponse<PaymentEntity>> AuthorizeAsync(string orderId, AuthorizeOrderRequest request, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentsApi.Authorize(orderId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Submit or Resend OTP. Use this API to submit or resend OTP if you use Native OTP for authentication of card payments.</summary>
    public Task<CashfreeResponse<OrderAuthenticateEntity>> AuthenticateAsync(string cfPaymentId, OrderAuthenticatePaymentRequest request, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentsApi.Authenticate(cfPaymentId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get Payment by ID. Use this API to view payment details of an order for a payment ID.</summary>
    public Task<CashfreeResponse<PaymentEntity>> GetAsync(string orderId, string cfPaymentId, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentsApi.Get(orderId, cfPaymentId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get Payments for an Order. Use this API to view all payment details for an order.</summary>
    public Task<CashfreeResponse<List<PaymentEntity>>> ListAsync(string orderId, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentsApi.List(orderId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Order Pay. Use this API when you have already created the order using Create Order API and want Cashfree to process the payment. To use this API S2S flag needs to be enabled from the backend. In case you want to use this API for plain cards payments also, the PCI DSS flag is required, for more information fill out the Support Form.</summary>
    public Task<CashfreeResponse<PayOrderEntity>> PayAsync(PayOrderRequest request, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentsApi.Pay(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Order Pay Authorise Only. Use this API when an order has already been created and you want Cashfree to process the payment for authorisation only. To use this API, the 'AUTHORIZE_ONLY' flag must be enabled for your account. Submit Support Form to enable this feature.</summary>
    public Task<CashfreeResponse<PaymentEntity>> PayAuthorizeOnlyAsync(PayOrderAuthorizeOnlyRequest request, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentsApi.PayAuthorizeOnly(request, _transport.Headers(requestOptions), cancellationToken));
}
