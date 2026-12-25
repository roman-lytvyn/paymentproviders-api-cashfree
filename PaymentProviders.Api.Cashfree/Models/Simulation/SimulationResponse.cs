using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Payment simulation response.</summary>
public class SimulationResponse
{
    [JsonProperty("simulation_id")]
    public string? SimulationId { get; set; }

    [JsonProperty("entity")]
    public string? Entity { get; set; }

    [JsonProperty("entity_id")]
    public string? EntityId { get; set; }

    /// <summary>Entity simulation contains payment_status and payment_error_code.</summary>
    [JsonProperty("entity_simulation")]
    public EntitySimulationResponse? EntitySimulation { get; set; }
}
