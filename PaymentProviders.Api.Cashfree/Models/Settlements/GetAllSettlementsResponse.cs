using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Paginated response for Get All Settlements API.</summary>
public class GetAllSettlementsResponse
{
    /// <summary>Cursor for the next set of settlements. Pass this value in the next API call to fetch the next page. Null if there are no more settlements.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }

    [JsonProperty("data")]
    public List<GetAllSettlementsResponseDataInner>? Data { get; set; }

    /// <summary>Number of settlement records returned in this response.</summary>
    [JsonProperty("limit")]
    public long? Limit { get; set; }
}
