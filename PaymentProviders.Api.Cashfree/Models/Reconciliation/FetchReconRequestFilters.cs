using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class FetchReconRequestFilters
{
    /// <summary>Specify the start date from when you want the settlement reconciliation details.</summary>
    [JsonProperty("start_date")]
    public string? StartDate { get; set; }

    /// <summary>Specify the end date till when you want the settlement reconciliation details.</summary>
    [JsonProperty("end_date")]
    public string? EndDate { get; set; }
}
