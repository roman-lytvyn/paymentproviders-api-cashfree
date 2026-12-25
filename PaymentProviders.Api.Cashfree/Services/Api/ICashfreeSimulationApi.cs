using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cashfree.Models;
using Refit;

namespace PaymentProviders.Api.Cashfree.Services.Api;

internal interface ICashfreeSimulationApi
{
    [Get("/simulate/settlement/{simulationId}")]
    Task<ApiResponse<SettlementSimulationResponse>> GetSettlementSimulation(string simulationId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/simulate/{simulationId}")]
    Task<ApiResponse<SimulationResponse>> GetSimulation(string simulationId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/simulate")]
    Task<ApiResponse<SimulationResponse>> SimulatePayment([Body] SimulateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/simulate/settlement")]
    Task<ApiResponse<SettlementSimulationResponse>> SimulateSettlement([Body] SimulateSettlementRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
