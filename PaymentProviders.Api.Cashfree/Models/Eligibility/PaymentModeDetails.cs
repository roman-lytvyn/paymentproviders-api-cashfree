using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>payment mode eligiblity object.</summary>
public class PaymentModeDetails
{
    [JsonProperty("nick")]
    public string? Nick { get; set; }

    [JsonProperty("display")]
    public string? Display { get; set; }

    [JsonProperty("eligibility")]
    public bool? Eligibility { get; set; }

    [JsonProperty("code")]
    public decimal? Code { get; set; }
}
