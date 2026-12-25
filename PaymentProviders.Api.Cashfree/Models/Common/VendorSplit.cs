using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Cashfree.Transport;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Use to split order when cashfree's Easy Split is enabled for your account.</summary>
public class VendorSplit
{
    /// <summary>Vendor id created in Cashfree system.</summary>
    [JsonProperty("vendor_id")]
    public string? VendorId { get; set; }

    /// <summary>Amount which will be associated with this vendor.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>Percentage of order amount which shall get added to vendor account.</summary>
    [JsonProperty("percentage")]
    public decimal? Percentage { get; set; }

    /// <summary>Custom Tags in the form of {"key":"value"} which can be passed for an order. A maximum of 10 tags can be added.</summary>
    [JsonProperty("tags")]
    [JsonConverter(typeof(FreeFormMapConverter))]
    public Dictionary<string, string>? Tags { get; set; }
}
