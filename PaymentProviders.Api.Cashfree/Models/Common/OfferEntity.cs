using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Offer entity object.</summary>
public class OfferEntity
{
    [JsonProperty("offer_id")]
    public string? OfferId { get; set; }

    [JsonProperty("offer_status")]
    public string? OfferStatus { get; set; }

    [JsonProperty("order_amount")]
    public decimal? OrderAmount { get; set; }

    [JsonProperty("payable_amount")]
    public decimal? PayableAmount { get; set; }

    /// <summary>Offer meta response details object.</summary>
    [JsonProperty("offer_meta")]
    public OfferMetaResponse? OfferMeta { get; set; }

    /// <summary>Offer terms and condition object.</summary>
    [JsonProperty("offer_tnc")]
    public OfferTncResponse? OfferTnc { get; set; }

    /// <summary>Offer details response and type.</summary>
    [JsonProperty("offer_details")]
    public OfferDetailsResponse? OfferDetails { get; set; }

    /// <summary>Offer validation object.</summary>
    [JsonProperty("offer_validations")]
    public OfferValidationsResponse? OfferValidations { get; set; }

    [JsonProperty("redemption_amount")]
    public decimal? RedemptionAmount { get; set; }

    [JsonProperty("platform")]
    public string? Platform { get; set; }
}
