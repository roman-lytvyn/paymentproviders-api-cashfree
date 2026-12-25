using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class OrderSettlementEntitySettlementDetails
{
    /// <summary>Unique ID to identify the settlement.</summary>
    [JsonProperty("cf_settlement_id")]
    public string? CfSettlementId { get; set; }

    /// <summary>Status of the linked settlement.</summary>
    /// <seealso cref="OrderSettlementEntitySettlementDetailsStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Human-readable description of the settlement status.</summary>
    [JsonProperty("status_description")]
    public string? StatusDescription { get; set; }

    /// <summary>Unique transaction reference number of the settlement.</summary>
    [JsonProperty("settlement_utr")]
    public string? SettlementUtr { get; set; }

    /// <summary>Date and time when the settlement was initiated.</summary>
    [JsonProperty("settlement_initiated_on")]
    public string? SettlementInitiatedOn { get; set; }

    /// <summary>Date and time when the settlement was processed.</summary>
    [JsonProperty("settlement_processed_on")]
    public string? SettlementProcessedOn { get; set; }

    /// <summary>Currency of the settlement.</summary>
    [JsonProperty("settlement_currency")]
    public string? SettlementCurrency { get; set; }

    /// <summary>Type of settlement. Example - NORMAL_SETTLEMENT.</summary>
    [JsonProperty("settlement_type")]
    public string? SettlementType { get; set; }
}
