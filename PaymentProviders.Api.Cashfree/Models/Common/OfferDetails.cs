using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Offer details and type.</summary>
public class OfferDetails
{
    /// <summary>Offer Type for the Offer.</summary>
    /// <seealso cref="OfferDetailsOfferType"/>
    [JsonProperty("offer_type")]
    public string? OfferType { get; set; }

    /// <summary>detils of the discount object of offer.</summary>
    [JsonProperty("discount_details")]
    public DiscountDetails? DiscountDetails { get; set; }

    /// <summary>Cashback detail boject.</summary>
    [JsonProperty("cashback_details")]
    public CashbackDetails? CashbackDetails { get; set; }
}
