using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Charges accociated with the order.</summary>
public class ChargesEntity
{
    /// <summary>Shipping charge of the order.</summary>
    [JsonProperty("shipping_charges")]
    public decimal? ShippingCharges { get; set; }

    /// <summary>COD handling fee for order.</summary>
    [JsonProperty("cod_handling_charges")]
    public decimal? CodHandlingCharges { get; set; }
}
