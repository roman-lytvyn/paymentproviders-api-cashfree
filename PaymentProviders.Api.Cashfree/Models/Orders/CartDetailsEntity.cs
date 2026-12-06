using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Cart Details in the Order Entity Response.</summary>
public class CartDetailsEntity
{
    /// <summary>ID of the cart that was created.</summary>
    [JsonProperty("cart_id")]
    public string? CartId { get; set; }
}
