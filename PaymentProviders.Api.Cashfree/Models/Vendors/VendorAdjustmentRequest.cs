using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Vendor Adjustment Request Body.</summary>
public class VendorAdjustmentRequest
{
    /// <summary>The unique identifier of the vendor to whom the adjustment is applied.</summary>
    [JsonProperty("vendor_id")]
    public string? VendorId { get; set; }

    /// <summary>The unique identifier for the adjustment transaction.</summary>
    [JsonProperty("adjustment_id")]
    public long? AdjustmentId { get; set; }

    /// <summary>The adjustment amount to be applied.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>The type of adjustment. Possible values: CREDIT, DEBIT.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Remarks for the adjustment transaction, if any.</summary>
    [JsonProperty("remarks")]
    public string? Remarks { get; set; }
}
