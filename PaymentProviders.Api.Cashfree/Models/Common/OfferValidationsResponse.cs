using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Offer validation object.</summary>
public class OfferValidationsResponse
{
    /// <summary>Maximum Amount for Offer to be Applicable.</summary>
    [JsonProperty("max_allowed")]
    public decimal? MaxAllowed { get; set; }

    /// <summary>Minimum Amount for Offer to be Applicable.</summary>
    [JsonProperty("min_amount")]
    public decimal? MinAmount { get; set; }

    [JsonProperty("payment_method")]
    public OfferValidationsResponsePaymentMethod? PaymentMethod { get; set; }
}
