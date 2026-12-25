using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Specify the filters for the desired use case.</summary>
public class VendorReconRequestFilters
{
    /// <summary>Specify the Settlement ID for which you want to fetch the order details. Relevant for "View Split Order Details Using Settlement ID".</summary>
    [JsonProperty("settlement_id")]
    public long? SettlementId { get; set; }

    /// <summary>Specify the Vendor ID for which you want to fetch the recon details. Relevant for "Vendor Recon Using Vendor ID &amp; Time Interval".</summary>
    [JsonProperty("merchant_vendor_id")]
    public string? MerchantVendorId { get; set; }

    /// <summary>Start date for fetching reconciliation details. Relevant for "Vendor Recon for a Time Period" and "Vendor Recon Using Vendor ID &amp; Time Interval".</summary>
    [JsonProperty("start_date")]
    public string? StartDate { get; set; }

    /// <summary>End date for fetching reconciliation details. Relevant for "Vendor Recon for a Time Period" and "Vendor Recon Using Vendor ID &amp; Time Interval".</summary>
    [JsonProperty("end_date")]
    public string? EndDate { get; set; }
}
