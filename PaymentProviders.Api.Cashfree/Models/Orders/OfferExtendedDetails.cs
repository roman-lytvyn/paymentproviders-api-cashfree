using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Details of the offer which got applied to the paid order.</summary>
public class OfferExtendedDetails
{
    [JsonProperty("offer_id")]
    public string? OfferId { get; set; }

    [JsonProperty("offer_status")]
    public string? OfferStatus { get; set; }

    /// <summary>Offer meta details object.</summary>
    [JsonProperty("offer_meta")]
    public OfferMeta? OfferMeta { get; set; }

    /// <summary>Offer terms and condition object.</summary>
    [JsonProperty("offer_tnc")]
    public OfferTnc? OfferTnc { get; set; }

    /// <summary>Offer details and type.</summary>
    [JsonProperty("offer_details")]
    public OfferDetails? OfferDetails { get; set; }

    /// <summary>Offer validation object.</summary>
    [JsonProperty("offer_validations")]
    public OfferValidations? OfferValidations { get; set; }
}
