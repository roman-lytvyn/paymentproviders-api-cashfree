using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class CardOffer
{
    [JsonProperty("type")]
    public List<string>? Type { get; set; }

    /// <summary>Bank Name of Card.</summary>
    [JsonProperty("bank_name")]
    public string? BankName { get; set; }

    [JsonProperty("scheme_name")]
    public List<string>? SchemeName { get; set; }
}
