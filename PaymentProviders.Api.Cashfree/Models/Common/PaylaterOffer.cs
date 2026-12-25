using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class PaylaterOffer
{
    [JsonProperty("provider")]
    public string? Provider { get; set; }
}
