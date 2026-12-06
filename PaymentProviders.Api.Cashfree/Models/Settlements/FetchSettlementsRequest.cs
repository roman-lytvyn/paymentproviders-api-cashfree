using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Request to fetch settlement.</summary>
public class FetchSettlementsRequest
{
    /// <summary>To fetch the next set of settlements, pass the cursor received in the response to the next API call. To receive the data for the first time, pass the cursor as null. Limit would be number of settlements that you want to receive.</summary>
    [JsonProperty("pagination")]
    public FetchSettlementsRequestPagination? Pagination { get; set; }

    /// <summary>Specify either the Settlement ID, Settlement UTR, settlement status, or start date and end date to fetch the settlement details.</summary>
    [JsonProperty("filters")]
    public FetchSettlementsRequestFilters? Filters { get; set; }
}
