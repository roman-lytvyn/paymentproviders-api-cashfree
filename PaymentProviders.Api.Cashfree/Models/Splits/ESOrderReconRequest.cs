using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>ES Order Recon Request.</summary>
public class ESOrderReconRequest
{
    /// <summary>Provide the filter object details.</summary>
    [JsonProperty("filters")]
    public ESOrderReconRequestFilters? Filters { get; set; }

    /// <summary>Set limit based on your requirement. Pagination limit will fetch a set of orders, next set of orders can be generated using the cursor shared in previous response of the same API.</summary>
    [JsonProperty("pagination")]
    public ESOrderReconRequestPagination? Pagination { get; set; }
}
