using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Eligible paylater payment method.</summary>
public class EligibilityPaylaterEntity
{
    [JsonProperty("eligibility")]
    public bool? Eligibility { get; set; }

    [JsonProperty("entity_type")]
    public string? EntityType { get; set; }

    [JsonProperty("entity_value")]
    public string? EntityValue { get; set; }

    /// <summary>Paylater Entity.</summary>
    [JsonProperty("entity_details")]
    public PaylaterEntity? EntityDetails { get; set; }
}
