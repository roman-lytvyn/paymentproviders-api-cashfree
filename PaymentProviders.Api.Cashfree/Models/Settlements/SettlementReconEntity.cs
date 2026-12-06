using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Recon object for settlement.</summary>
public class SettlementReconEntity
{
    /// <summary>Specifies from where the next set of settlement details should be fetched.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }

    /// <summary>Number of settlements you want to fetch in the next iteration.</summary>
    [JsonProperty("limit")]
    public long? Limit { get; set; }

    [JsonProperty("data")]
    public List<SettlementReconEntityDataInner>? Data { get; set; }
}
