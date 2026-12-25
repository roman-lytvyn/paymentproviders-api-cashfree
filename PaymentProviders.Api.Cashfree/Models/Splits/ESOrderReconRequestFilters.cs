using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Provide the filter object details.</summary>
public class ESOrderReconRequestFilters
{
    /// <summary>Specify the start data from which you want to get the recon data.</summary>
    [JsonProperty("start_date")]
    public string? StartDate { get; set; }

    /// <summary>Specify the end data till which you want to get the recon data.</summary>
    [JsonProperty("end_date")]
    public string? EndDate { get; set; }

    /// <summary>Please provide list of order ids for which you want to get the recon data.</summary>
    [JsonProperty("order_ids")]
    public List<string>? OrderIds { get; set; }
}
