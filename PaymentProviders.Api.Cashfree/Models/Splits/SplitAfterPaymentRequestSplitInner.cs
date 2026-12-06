using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class SplitAfterPaymentRequestSplitInner
{
    /// <summary>Specify the merchant vendor ID to split the payment.</summary>
    [JsonProperty("vendor_id")]
    public string? VendorId { get; set; }

    /// <summary>Specify the amount to be split to the vendor.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>Specify the percentage of amount to be split.</summary>
    [JsonProperty("percentage")]
    public decimal? Percentage { get; set; }

    /// <summary>Custom Tags in the form of {"key":"value"} which can be passed for an order. A maximum of 10 tags can be added.</summary>
    [JsonProperty("tags")]
    public Dictionary<string, object>? Tags { get; set; }
}
