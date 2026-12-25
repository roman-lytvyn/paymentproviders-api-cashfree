using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class ProductConditionsEntity
{
    /// <summary>The Action key in the conditions array specifies whether a condition is allowed or denied for the specified rule or feature.</summary>
    [JsonProperty("action")]
    public string? Action { get; set; }

    /// <summary>key of the condition.</summary>
    [JsonProperty("key")]
    public string? Key { get; set; }

    /// <summary>Values set for the condition.</summary>
    [JsonProperty("values")]
    public List<string>? Values { get; set; }
}
