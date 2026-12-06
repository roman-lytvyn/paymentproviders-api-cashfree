using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>ES Order Recon Response.</summary>
public class ESOrderReconResponse
{
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }

    [JsonProperty("data")]
    public List<ESOrderReconResponseDataInner>? Data { get; set; }

    [JsonProperty("limit")]
    public long? Limit { get; set; }
}
