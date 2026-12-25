using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class GetCardBinRequest
{
    /// <summary>Card number, minimum first 8 digits are required.</summary>
    [JsonProperty("card_number")]
    public string? CardNumber { get; set; }
}
