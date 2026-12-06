using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class ProductConditions
{
    /// <summary>The Action key in the conditions array specifies whether a condition should "ALLOW" or "DENY" the specified rule or feature.</summary>
    [JsonProperty("action")]
    public string? Action { get; set; }

    /// <summary>Specify what you're trying to configure, such as "features.".</summary>
    [JsonProperty("key")]
    public string? Key { get; set; }

    /// <summary>Define the values you need to set within the conditions in this array, such as "checkoutCollectAddress", "checkoutAuthenticate".</summary>
    [JsonProperty("values")]
    public List<string>? Values { get; set; }
}
