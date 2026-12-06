using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Specify either the Settlement ID, Settlement UTR, settlement status, or start date and end date to fetch the settlement details.</summary>
public class FetchSettlementsRequestFilters
{
    /// <summary>List of settlement IDs for which you want the settlement reconciliation details.</summary>
    [JsonProperty("cf_settlement_ids")]
    public List<string>? CfSettlementIds { get; set; }

    /// <summary>List of settlement UTRs for which you want the settlement reconciliation details.</summary>
    [JsonProperty("settlement_utrs")]
    public List<string>? SettlementUtrs { get; set; }

    /// <summary>List of settlement statuses to filter by. Possible values are SUCCESS, PENDING, PENDING_WITH_CASHFREE, PENDING_WITH_BANK, FAILED.</summary>
    [JsonProperty("settlement_status")]
    public List<string>? SettlementStatus { get; set; }

    /// <summary>Specify the start date from when you want the settlement reconciliation details.</summary>
    [JsonProperty("start_date")]
    public string? StartDate { get; set; }

    /// <summary>Specify the end date till when you want the settlement reconciliation details.</summary>
    [JsonProperty("end_date")]
    public string? EndDate { get; set; }
}
