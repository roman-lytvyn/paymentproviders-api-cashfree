using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class UpiDetails
{
    [JsonProperty("vpa")]
    public string? Vpa { get; set; }

    [JsonProperty("account_holder")]
    public string? AccountHolder { get; set; }
}
