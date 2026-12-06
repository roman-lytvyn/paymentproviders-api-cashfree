using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class TransferDetailsTagsInner
{
    [JsonProperty("product")]
    public string? Product { get; set; }

    [JsonProperty("size")]
    public decimal? Size { get; set; }
}
