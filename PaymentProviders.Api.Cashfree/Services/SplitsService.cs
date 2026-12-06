using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cashfree.Models;
using PaymentProviders.Api.Cashfree.Transport;

namespace PaymentProviders.Api.Cashfree.Services;

public sealed partial class SplitsService
{
    private readonly CashfreeTransport _transport;

    internal SplitsService(CashfreeTransport transport) => _transport = transport;

    /// <summary>Split After Payment. The Split After Payment API splits payments to vendors after customers successfully complete a payment. After you receive a successful payment confirmation, wait 2 minutes before you call this API endpoint.</summary>
    public Task<CashfreeResponse<SplitAfterPaymentResponse>> SplitAfterPaymentAsync(string orderId, SplitAfterPaymentRequest? request = null, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SplitsApi.SplitAfterPayment(orderId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create Static Split Configuration. This API will create a static split scheme wherein you can define the split type and the vendor-wise split percentage.</summary>
    public Task<CashfreeResponse<StaticSplitResponse>> StaticSplitAsync(StaticSplitRequest? request = null, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SplitsApi.StaticSplit(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get Split and Settlement Details by OrderID. Use this API to get all the split details, settled and unsettled transactions details of each vendor who were part of a particular order by providing order Id or start date and end date.</summary>
    public Task<CashfreeResponse<SplitOrderReconSuccessResponse>> GetOrderAsync(string orderId, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SplitsApi.GetOrder(orderId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get Split and Settlement Details by OrderID v2.0. Use this API to get all the split details, settled and unsettled transactions details of each vendor who were part of a particular order by providing order Id or start date and end date.</summary>
    public Task<CashfreeResponse<ESOrderReconResponse>> ReconcileOrdersAsync(ESOrderReconRequest? request = null, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SplitsApi.ReconcileOrders(request, _transport.Headers(requestOptions), cancellationToken));
}
