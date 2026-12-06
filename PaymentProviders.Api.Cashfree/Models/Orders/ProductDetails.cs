using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Specify the required configurations for this feature.</summary>
public class ProductDetails
{
    /// <summary>Option to enable or disable the feature.</summary>
    [JsonProperty("enabled")]
    public bool? Enabled { get; set; }

    /// <summary>The conditions array allows to configure rules by adding condition objects with specific parameters for feature configurations.</summary>
    [JsonProperty("conditions")]
    public List<ProductConditions>? Conditions { get; set; }
}
