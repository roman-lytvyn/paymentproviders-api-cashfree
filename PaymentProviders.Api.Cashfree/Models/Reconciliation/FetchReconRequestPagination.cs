using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>To fetch the next set of settlements, pass the cursor received in the response to the next API call. To receive the data for the first time, pass the cursor as null. Limit would be number of settlements that you want to receive.</summary>
public class FetchReconRequestPagination
{
    /// <summary>Number of settlements you want to fetch in the next iteration. Maximum limit is 1000, default value is 10.</summary>
    [JsonProperty("limit")]
    public long? Limit { get; set; }

    /// <summary>Specifies from where the next set of settlement details should be fetched.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }
}
