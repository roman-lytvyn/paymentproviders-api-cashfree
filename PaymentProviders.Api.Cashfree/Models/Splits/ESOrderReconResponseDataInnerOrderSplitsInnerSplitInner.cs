using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Cashfree.Transport;

namespace PaymentProviders.Api.Cashfree.Models;

public class ESOrderReconResponseDataInnerOrderSplitsInnerSplitInner
{
    [JsonProperty("merchant_vendor_id")]
    public string? MerchantVendorId { get; set; }

    [JsonProperty("percentage")]
    public decimal? Percentage { get; set; }

    [JsonProperty("tags")]
    [JsonConverter(typeof(FreeFormMapConverter))]
    public Dictionary<string, string>? Tags { get; set; }
}
