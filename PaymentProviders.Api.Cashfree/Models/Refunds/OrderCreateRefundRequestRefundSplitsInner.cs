using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class OrderCreateRefundRequestRefundSplitsInner
{
    /// <summary>Vendor id created in Cashfree system.</summary>
    [JsonProperty("vendor_id")]
    public string? VendorId { get; set; }

    /// <summary>Amount which will be associated with this vendor.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>Custom Tags in the form of {"key":"value"} which can be passed for an order. A maximum of 10 tags can be added.</summary>
    [JsonProperty("tags")]
    public Dictionary<string, Dictionary<string, dynamic>>? Tags { get; set; }
}
