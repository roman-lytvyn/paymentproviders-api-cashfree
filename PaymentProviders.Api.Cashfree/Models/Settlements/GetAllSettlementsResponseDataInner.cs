using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class GetAllSettlementsResponseDataInner
{
    /// <summary>Unique ID to identify the settlement.</summary>
    [JsonProperty("cf_settlement_id")]
    public string? CfSettlementId { get; set; }

    /// <summary>Status of the settlement.</summary>
    /// <seealso cref="GetAllSettlementsResponseDataInnerStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Human-readable description of the settlement status.</summary>
    [JsonProperty("status_description")]
    public string? StatusDescription { get; set; }

    /// <summary>Unique transaction reference number of the settlement.</summary>
    [JsonProperty("settlement_utr")]
    public string? SettlementUtr { get; set; }

    /// <summary>Start of the payment period included in this settlement.</summary>
    [JsonProperty("payment_from")]
    public string? PaymentFrom { get; set; }

    /// <summary>End of the payment period included in this settlement.</summary>
    [JsonProperty("payment_till")]
    public string? PaymentTill { get; set; }

    /// <summary>Date and time when the settlement was initiated.</summary>
    [JsonProperty("settlement_initiated_on")]
    public string? SettlementInitiatedOn { get; set; }

    /// <summary>Date and time when the settlement was processed.</summary>
    [JsonProperty("settlement_processed_on")]
    public string? SettlementProcessedOn { get; set; }

    /// <summary>Net amount of transactions that was a part of this settlement.</summary>
    [JsonProperty("payment_amount")]
    public decimal? PaymentAmount { get; set; }

    /// <summary>PG service charges that were deducted in this settlement.</summary>
    [JsonProperty("pg_service_charge")]
    public decimal? PgServiceCharge { get; set; }

    /// <summary>PG service taxes that were deducted in this settlement.</summary>
    [JsonProperty("pg_service_tax")]
    public decimal? PgServiceTax { get; set; }

    /// <summary>Adjustments that were a part of this settlement.</summary>
    [JsonProperty("adjustment")]
    public decimal? Adjustment { get; set; }

    /// <summary>Settlement charges that were deducted in this settlement.</summary>
    [JsonProperty("settlement_charge")]
    public decimal? SettlementCharge { get; set; }

    /// <summary>Settlement taxes that were deducted in this settlement.</summary>
    [JsonProperty("settlement_tax")]
    public decimal? SettlementTax { get; set; }

    /// <summary>Split service charges that were deducted in this settlement.</summary>
    [JsonProperty("split_service_charge")]
    public decimal? SplitServiceCharge { get; set; }

    /// <summary>Split service taxes that were deducted in this settlement.</summary>
    [JsonProperty("split_service_tax")]
    public decimal? SplitServiceTax { get; set; }

    /// <summary>Vendor commission/split that was deducted in this settlement.</summary>
    [JsonProperty("vendor_commission")]
    public decimal? VendorCommission { get; set; }

    /// <summary>Amount that was settled to the merchant's bank account.</summary>
    [JsonProperty("amount_settled")]
    public decimal? AmountSettled { get; set; }

    /// <summary>Indicates how Cashfree's service charges are applied for this settlement.</summary>
    /// <seealso cref="GetAllSettlementsResponseDataInnerChargeType"/>
    [JsonProperty("charge_type")]
    public string? ChargeType { get; set; }

    /// <summary>Type of settlement. Example - NORMAL_SETTLEMENT.</summary>
    [JsonProperty("settlement_type")]
    public string? SettlementType { get; set; }
}
