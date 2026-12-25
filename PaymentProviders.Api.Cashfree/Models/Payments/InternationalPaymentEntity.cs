using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>International payment details.</summary>
public class InternationalPaymentEntity
{
    [JsonProperty("international")]
    public bool? International { get; set; }
}
