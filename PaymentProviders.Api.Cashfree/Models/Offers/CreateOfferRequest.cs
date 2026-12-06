using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>create offer backend request object.</summary>
public class CreateOfferRequest
{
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
