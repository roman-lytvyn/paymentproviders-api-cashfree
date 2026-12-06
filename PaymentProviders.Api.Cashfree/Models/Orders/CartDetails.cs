using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>The cart details that are necessary like shipping address, billing address and more.</summary>
public class CartDetails
{
    [JsonProperty("customer_note")]
    public string? CustomerNote { get; set; }

    [JsonProperty("shipping_charge")]
    public decimal? ShippingCharge { get; set; }

    /// <summary>Name of the cart.</summary>
    [JsonProperty("cart_name")]
    public string? CartName { get; set; }

    /// <summary>Address given for cart details.</summary>
    [JsonProperty("customer_shipping_address")]
    public CartAddress? CustomerShippingAddress { get; set; }

    /// <summary>Address given for cart details.</summary>
    [JsonProperty("customer_billing_address")]
    public CartAddress? CustomerBillingAddress { get; set; }

    [JsonProperty("cart_items")]
    public List<CartItem>? CartItems { get; set; }
}
