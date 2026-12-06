using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class SettlementReconEntityDataInnerSettlementDetails
{
    /// <summary>Unique ID to identify the settlement.</summary>
    [JsonProperty("cf_settlement_id")]
    public string? CfSettlementId { get; set; }

    /// <summary>Date and time when the settlement was processed.</summary>
    [JsonProperty("settlement_date")]
    public string? SettlementDate { get; set; }

    /// <summary>Unique transaction reference number of the settlement.</summary>
    [JsonProperty("settlement_utr")]
    public string? SettlementUtr { get; set; }

    /// <summary>Service charge that is applicable for splitting the payment.</summary>
    [JsonProperty("split_service_charge")]
    public decimal? SplitServiceCharge { get; set; }

    /// <summary>Service tax applicable for splitting the amount to vendors.</summary>
    [JsonProperty("split_service_tax")]
    public decimal? SplitServiceTax { get; set; }

    /// <summary>Vendor commission applicable for this transaction.</summary>
    [JsonProperty("vendor_commission")]
    public decimal? VendorCommission { get; set; }

    /// <summary>Date and time from settlement computed.</summary>
    [JsonProperty("payment_from")]
    public string? PaymentFrom { get; set; }

    /// <summary>Date and time till settlement computed.</summary>
    [JsonProperty("payment_till")]
    public string? PaymentTill { get; set; }

    /// <summary>If any reason for settlement failure.</summary>
    [JsonProperty("reason")]
    public string? Reason { get; set; }

    /// <summary>Remarks related for settlement.</summary>
    [JsonProperty("remarks")]
    public string? Remarks { get; set; }

    /// <summary>Service charge for the transactions.</summary>
    [JsonProperty("service_charge")]
    public decimal? ServiceCharge { get; set; }

    /// <summary>Service tax for the transactions.</summary>
    [JsonProperty("service_tax")]
    public decimal? ServiceTax { get; set; }

    /// <summary>Settlement Service Charge.</summary>
    [JsonProperty("settlement_charge")]
    public decimal? SettlementCharge { get; set; }

    /// <summary>Date and time when Settlement initiated.</summary>
    [JsonProperty("settlement_initiated_on")]
    public string? SettlementInitiatedOn { get; set; }

    /// <summary>Settlement Service Tax.</summary>
    [JsonProperty("settlement_tax")]
    public decimal? SettlementTax { get; set; }

    /// <summary>Type of Settlement, Example - Normal Settlement.</summary>
    [JsonProperty("settlement_type")]
    public string? SettlementType { get; set; }
}
