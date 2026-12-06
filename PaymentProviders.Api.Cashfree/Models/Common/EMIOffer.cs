using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class EMIOffer
{
    /// <summary>Type of emi offer. Possible values are <c>credit_card_emi</c>, <c>debit_card_emi</c>, <c>cardless_emi</c>.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Bank Name.</summary>
    [JsonProperty("issuer")]
    public string? Issuer { get; set; }

    [JsonProperty("tenures")]
    public List<long>? Tenures { get; set; }
}
