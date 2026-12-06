using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Specify either the Settlement ID, Settlement UTR, or date range filters to fetch the settlement details.</summary>
public class SettlementFetchReconRequestFilters
{
    /// <summary>List of settlement IDs for which you want the settlement reconciliation details.</summary>
    [JsonProperty("cf_settlement_ids")]
    public List<long>? CfSettlementIds { get; set; }

    /// <summary>List of settlement UTRs for which you want the settlement reconciliation details.</summary>
    [JsonProperty("settlement_utrs")]
    public List<string>? SettlementUtrs { get; set; }

    /// <summary>Filter events by settlement initiation start date. Use ISO8601 format.</summary>
    [JsonProperty("start_date_initiated_on")]
    public string? StartDateInitiatedOn { get; set; }

    /// <summary>Filter events by settlement initiation end date. Use ISO8601 format.</summary>
    [JsonProperty("end_date_initiated_on")]
    public string? EndDateInitiatedOn { get; set; }

    /// <summary>Filter events by settlement processed start date. Use ISO8601 format.</summary>
    [JsonProperty("start_date_processed_on")]
    public string? StartDateProcessedOn { get; set; }

    /// <summary>Filter events by settlement processed end date. Use ISO8601 format.</summary>
    [JsonProperty("end_date_processed_on")]
    public string? EndDateProcessedOn { get; set; }

    /// <summary>Deprecated: Use start_date_initiated_on or start_date_processed_on instead. Specify the start date from when you want the settlement reconciliation details.</summary>
    [JsonProperty("start_date")]
    public string? StartDate { get; set; }

    /// <summary>Deprecated: Use end_date_initiated_on or end_date_processed_on instead. Specify the end date till when you want the settlement reconciliation details.</summary>
    [JsonProperty("end_date")]
    public string? EndDate { get; set; }
}
