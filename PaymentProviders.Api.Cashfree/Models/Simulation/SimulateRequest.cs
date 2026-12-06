using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Request body for simulation.</summary>
public class SimulateRequest
{
    /// <summary>Entity type should be PAYMENTS, SUBS_PAYMENTS OR VBA_TRANSFER only.</summary>
    /// <seealso cref="SimulateRequestEntity"/>
    [JsonProperty("entity")]
    public string? Entity { get; set; }

    /// <summary>If the entity type is PAYMENTS, the entity_id will be the cf_payment_id. If the entity type is SUBS_PAYMENTS, the entity_id will be the payment_id. If the entity type is VBA_TRANSFER, the entity_id will be the vba_account_number.</summary>
    [JsonProperty("entity_id")]
    public string? EntityId { get; set; }

    /// <summary>Entity simulation contains payment_status and payment_error_code.</summary>
    [JsonProperty("entity_simulation")]
    public EntitySimulationRequest? EntitySimulation { get; set; }

    /// <summary>VBA simulation contains VBA and remitter information for simulation.</summary>
    [JsonProperty("vba_simulation")]
    public VBASimulationRequest? VbaSimulation { get; set; }
}
