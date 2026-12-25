using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>detils of the discount object of offer.</summary>
public class DiscountDetails
{
    /// <summary>Type of discount.</summary>
    /// <seealso cref="DiscountDetailsDiscountType"/>
    [JsonProperty("discount_type")]
    public string? DiscountType { get; set; }

    /// <summary>Value of Discount.</summary>
    [JsonProperty("discount_value")]
    public decimal? DiscountValue { get; set; }

    /// <summary>Maximum Value of Discount allowed.</summary>
    [JsonProperty("max_discount_amount")]
    public decimal? MaxDiscountAmount { get; set; }
}
