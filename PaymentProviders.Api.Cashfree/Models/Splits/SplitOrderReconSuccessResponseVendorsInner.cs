using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class SplitOrderReconSuccessResponseVendorsInner
{
    /// <summary>Unique identifier for the vendor.</summary>
    [JsonProperty("vendor_id")]
    public string? VendorId { get; set; }

    /// <summary>Settlement ID associated with the vendor.</summary>
    [JsonProperty("settlement_id")]
    public long? SettlementId { get; set; }

    /// <summary>Settlement amount allocated to the vendor.</summary>
    [JsonProperty("settlement_amount")]
    public decimal? SettlementAmount { get; set; }

    /// <summary>Date and time when the vendor is eligible for the settlement.</summary>
    [JsonProperty("settlement_eligibility_date")]
    public string? SettlementEligibilityDate { get; set; }
}
