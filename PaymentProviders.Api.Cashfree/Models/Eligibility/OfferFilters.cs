using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Cashfree.Transport;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Filter for offers.</summary>
public class OfferFilters
{
    /// <summary>Array of offer_type to be filtered.</summary>
    [JsonProperty("offer_type", ItemConverterType = typeof(FreeFormMapConverter))]
    public List<Dictionary<string, string>>? OfferType { get; set; }
}
