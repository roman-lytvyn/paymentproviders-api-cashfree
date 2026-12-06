using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class OfferNBNetbanking
{
    [JsonProperty("bank_name")]
    public string? BankName { get; set; }
}
