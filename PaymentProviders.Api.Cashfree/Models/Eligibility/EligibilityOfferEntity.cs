using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Eligible offer object.</summary>
public class EligibilityOfferEntity
{
    [JsonProperty("eligibility")]
    public bool? Eligibility { get; set; }

    [JsonProperty("entity_type")]
    public string? EntityType { get; set; }

    [JsonProperty("entity_value")]
    public string? EntityValue { get; set; }

    /// <summary>Offer entity object.</summary>
    [JsonProperty("entity_details")]
    public OfferEntity? EntityDetails { get; set; }
}
