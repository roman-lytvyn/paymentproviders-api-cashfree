using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class StaticSplitResponseSchemeInner
{
    [JsonProperty("merchant_vendor_id")]
    public string? MerchantVendorId { get; set; }

    [JsonProperty("percentage")]
    public string? Percentage { get; set; }
}
