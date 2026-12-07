using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Filter for offers.</summary>
public class OfferFilters
{
    /// <summary>Array of offer_type to be filtered.</summary>
    [JsonProperty("offer_type")]
    public List<Dictionary<string, dynamic>>? OfferType { get; set; }
}
