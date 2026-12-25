using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cashfree.Models;
using PaymentProviders.Api.Cashfree.Transport;

namespace PaymentProviders.Api.Cashfree.Services;

public sealed partial class OrdersService
{
    private readonly CashfreeTransport _transport;

    internal OrdersService(CashfreeTransport transport) => _transport = transport;

    /// <summary>Create Order. An order is an entity which has a amount and currency associated with it. It is something for which you want to collect payment for. Use this API to create orders with Cashfree from your backend to get a <c>payment_sessions_id</c>. You can use the <c>payment_sessions_id</c> to create a transaction for the order.</summary>
    public Task<CashfreeResponse<OrderEntity>> CreateAsync(CreateOrderRequest request, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OrdersApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get Order. Use this API to fetch the order that was created at Cashfree's using the <c>order_id</c>. ## When to use this API - To check the status of your order</summary>
    public Task<CashfreeResponse<OrderEntity>> GetAsync(string orderId, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OrdersApi.Get(orderId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Terminate Order. Use this API to terminate the order that was created at Cashfree's using the <c>order_id</c>.</summary>
    public Task<CashfreeResponse<OrderEntity>> TerminateAsync(string orderId, TerminateOrderRequest request, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OrdersApi.Terminate(orderId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get Order Extended. Use this API to fetch the order related data like address,cart,offers,customer details etc using the Cashfree's <c>order_id</c>. ## When to use this API - To get the extended data associated with order.</summary>
    public Task<CashfreeResponse<OrderExtendedDataEntity>> GetExtendedDataAsync(string orderId, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OrdersApi.GetExtendedData(orderId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update Order Extended. Use this api to update the order related data like shipment details,order delivery status etc. ## When to use this API - To provide/update the shipment details or order delivery status. - Once the order is PAID.</summary>
    public Task<CashfreeResponse<UpdateOrderExtendedDataEntity>> UpdateExtendedDataAsync(string orderId, UpdateOrderExtendedRequest request, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OrdersApi.UpdateExtendedData(orderId, request, _transport.Headers(requestOptions), cancellationToken));
}
