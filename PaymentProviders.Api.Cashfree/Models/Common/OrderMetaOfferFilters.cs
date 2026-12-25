using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Allow or deny specific offers.</summary>
public class OrderMetaOfferFilters
{
    /// <summary>Defines whether to allow or deny the specified offers.</summary>
    /// <seealso cref="OrderMetaOfferFiltersAction"/>
    [JsonProperty("action")]
    public string? Action { get; set; }

    /// <summary>List of offer identifiers.</summary>
    [JsonProperty("values")]
    public List<string>? Values { get; set; }
}
