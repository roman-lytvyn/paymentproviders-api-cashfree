using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Configurations for this feature.</summary>
public class ProductDetailsEntity
{
    /// <summary>Whether the feature has been enabled for this order.</summary>
    [JsonProperty("enabled")]
    public bool? Enabled { get; set; }

    /// <summary>Configured condtions for the feature.</summary>
    [JsonProperty("conditions")]
    public List<ProductConditionsEntity>? Conditions { get; set; }
}
