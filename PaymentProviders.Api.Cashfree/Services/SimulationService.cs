using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cashfree.Models;
using PaymentProviders.Api.Cashfree.Transport;

namespace PaymentProviders.Api.Cashfree.Services;

public sealed partial class SimulationService
{
    private readonly CashfreeTransport _transport;

    internal SimulationService(CashfreeTransport transport) => _transport = transport;

    /// <summary>Fetch Settlement Simulation. Use this API to fetch the details of a simulated settlement.</summary>
    public Task<CashfreeResponse<SettlementSimulationResponse>> GetSettlementSimulationAsync(string simulationId, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SimulationApi.GetSettlementSimulation(simulationId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Fetch Simulation. Use this API to fetch simulated payment details.</summary>
    public Task<CashfreeResponse<SimulationResponse>> GetSimulationAsync(string simulationId, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SimulationApi.GetSimulation(simulationId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Simulate Payment. Use this API to simulate payment. To use this API you should first create an order using the Create Order API. Also, you need to create a payment with the same order.</summary>
    public Task<CashfreeResponse<SimulationResponse>> SimulatePaymentAsync(SimulateRequest request, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SimulationApi.SimulatePayment(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Simulate Settlement Payment. Use this API to simulate a settlement in the sandbox environment. First, create a successful order, and then call this API with the order ID to simulate the settlement for that order.</summary>
    public Task<CashfreeResponse<SettlementSimulationResponse>> SimulateSettlementAsync(SimulateSettlementRequest request, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SimulationApi.SimulateSettlement(request, _transport.Headers(requestOptions), cancellationToken));
}
