using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Set limit based on your requirement. Pagination limit will fetch a set of orders, next set of orders can be generated using the cursor shared in previous response of the same API.</summary>
public class ESOrderReconRequestPagination
{
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }

    /// <summary>Set the minimum/maximum limit for number of filtered data. Min value - 10, Max value - 100.</summary>
    [JsonProperty("limit")]
    public long? Limit { get; set; }
}
