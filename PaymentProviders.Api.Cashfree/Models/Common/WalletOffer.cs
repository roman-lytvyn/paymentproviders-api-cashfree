using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class WalletOffer
{
    [JsonProperty("provider")]
    public string? Provider { get; set; }
}
