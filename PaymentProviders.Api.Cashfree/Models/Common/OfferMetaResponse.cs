using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Offer meta response details object.</summary>
public class OfferMetaResponse
{
    /// <summary>Unique identifier for the Offer.</summary>
    [JsonProperty("offer_code")]
    public string? OfferCode { get; set; }

    /// <summary>Description for the Offer.</summary>
    [JsonProperty("offer_description")]
    public string? OfferDescription { get; set; }

    /// <summary>Expiry Time for the Offer.</summary>
    [JsonProperty("offer_end_time")]
    public string? OfferEndTime { get; set; }

    /// <summary>Start Time for the Offer.</summary>
    [JsonProperty("offer_start_time")]
    public string? OfferStartTime { get; set; }

    /// <summary>Title for the Offer.</summary>
    [JsonProperty("offer_title")]
    public string? OfferTitle { get; set; }
}
