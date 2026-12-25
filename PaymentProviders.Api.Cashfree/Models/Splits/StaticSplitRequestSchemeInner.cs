using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class StaticSplitRequestSchemeInner
{
    /// <summary>Specify the merchant vendor ID to create the split scheme for the payment.</summary>
    [JsonProperty("merchant_vendor_id")]
    public string? MerchantVendorId { get; set; }

    /// <summary>Specify the percentage of amount to be split.</summary>
    [JsonProperty("percentage")]
    public string? Percentage { get; set; }
}
