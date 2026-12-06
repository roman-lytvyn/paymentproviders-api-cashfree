using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Paylater Entity.</summary>
public class PaylaterEntity
{
    [JsonProperty("payment_method")]
    public string? PaymentMethod { get; set; }
}
