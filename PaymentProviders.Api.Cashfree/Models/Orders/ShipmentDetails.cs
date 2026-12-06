using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Shipment details associated with shipping of order like tracking company, tracking number,tracking urls etc.</summary>
public class ShipmentDetails
{
    /// <summary>Tracking company name associated with order.</summary>
    [JsonProperty("tracking_company")]
    public string? TrackingCompany { get; set; }

    /// <summary>Tracking Urls associated with order.</summary>
    [JsonProperty("tracking_urls")]
    public List<string>? TrackingUrls { get; set; }

    /// <summary>Tracking Numbers associated wih order.</summary>
    [JsonProperty("tracking_numbers")]
    public List<string>? TrackingNumbers { get; set; }
}
