using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Eligible payment methods details.</summary>
public class EligibilityPaymentMethodsEntity
{
    [JsonProperty("eligibility")]
    public bool? Eligibility { get; set; }

    [JsonProperty("entity_type")]
    public string? EntityType { get; set; }

    [JsonProperty("entity_value")]
    public string? EntityValue { get; set; }

    [JsonProperty("entity_details")]
    public EligibilityPaymentMethodsEntityEntityDetails? EntityDetails { get; set; }
}
