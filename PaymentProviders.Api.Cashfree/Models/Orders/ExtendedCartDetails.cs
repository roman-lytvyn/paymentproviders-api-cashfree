using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>The cart details that are necessary like shipping address, billing address and more.</summary>
public class ExtendedCartDetails
{
    /// <summary>Name of the cart.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("items")]
    public List<CartItem>? Items { get; set; }
}
