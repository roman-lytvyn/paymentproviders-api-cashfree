using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Eligiblty API request.</summary>
public class EligibilityFetchOffersRequest
{
    /// <summary>Offer Query Object.</summary>
    [JsonProperty("queries")]
    public OfferQueries? Queries { get; set; }

    /// <summary>Filter for offers.</summary>
    [JsonProperty("filters")]
    public OfferFilters? Filters { get; set; }
}
