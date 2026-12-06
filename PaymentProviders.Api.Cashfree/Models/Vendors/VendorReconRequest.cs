using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Vendor Recon Request body.</summary>
public class VendorReconRequest
{
    /// <summary>The merchant can set pagination limits based on their use case. The minimum limit is 10. Pagination will fetch a set of records, and the next set of records can be generated using the cursor provided in response to the first request for all reconciliation APIs.</summary>
    [JsonProperty("pagination")]
    public VendorReconRequestPagination? Pagination { get; set; }

    /// <summary>Specify the filters for the desired use case.</summary>
    [JsonProperty("filters")]
    public VendorReconRequestFilters? Filters { get; set; }
}
