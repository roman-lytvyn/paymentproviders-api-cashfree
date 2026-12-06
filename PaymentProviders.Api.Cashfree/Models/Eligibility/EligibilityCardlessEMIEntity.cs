using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Carless EMI eligible entity.</summary>
public class EligibilityCardlessEMIEntity
{
    [JsonProperty("eligibility")]
    public bool? Eligibility { get; set; }

    [JsonProperty("entity_type")]
    public string? EntityType { get; set; }

    [JsonProperty("entity_value")]
    public string? EntityValue { get; set; }

    /// <summary>cardless EMI object.</summary>
    [JsonProperty("entity_details")]
    public CardlessEMIEntity? EntityDetails { get; set; }
}
