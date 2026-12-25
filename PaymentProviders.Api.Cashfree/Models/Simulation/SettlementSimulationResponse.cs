using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Object to simulate a settlement request.</summary>
public class SettlementSimulationResponse
{
    /// <summary>A unique identifier for the simulation request.</summary>
    [JsonProperty("simulation_id")]
    public string? SimulationId { get; set; }

    /// <summary>Entity type for which the simulation is performed. Example: "SETTLEMENTS".</summary>
    [JsonProperty("entity")]
    public string? Entity { get; set; }

    /// <summary>List of simulated settlement IDs.</summary>
    [JsonProperty("settlement_ids")]
    public List<decimal>? SettlementIds { get; set; }

    /// <summary>Status of the simulation request. Example: "SUCCESS/FAILED/PENDING".</summary>
    [JsonProperty("simulation_status")]
    public string? SimulationStatus { get; set; }
}
