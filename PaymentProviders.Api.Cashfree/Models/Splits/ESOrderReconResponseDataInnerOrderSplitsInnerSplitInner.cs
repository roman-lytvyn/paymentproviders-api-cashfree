using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class ESOrderReconResponseDataInnerOrderSplitsInnerSplitInner
{
    [JsonProperty("merchant_vendor_id")]
    public string? MerchantVendorId { get; set; }

    [JsonProperty("percentage")]
    public decimal? Percentage { get; set; }

    [JsonProperty("tags")]
    public Dictionary<string, dynamic>? Tags { get; set; }
}
