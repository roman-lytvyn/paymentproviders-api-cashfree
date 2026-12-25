using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Offer terms and condition object.</summary>
public class OfferTnc
{
    /// <summary>TnC Type for the Offer. It can be either <c>text</c> or <c>link</c>.</summary>
    /// <seealso cref="OfferTncOfferTncType"/>
    [JsonProperty("offer_tnc_type")]
    public string? OfferTncType { get; set; }

    /// <summary>TnC for the Offer.</summary>
    [JsonProperty("offer_tnc_value")]
    public string? OfferTncValue { get; set; }
}
