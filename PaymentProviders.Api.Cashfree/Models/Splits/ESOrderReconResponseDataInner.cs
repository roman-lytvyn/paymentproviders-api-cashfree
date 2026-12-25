using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class ESOrderReconResponseDataInner
{
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    [JsonProperty("settlement_eligibility_time")]
    public string? SettlementEligibilityTime { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("merchant_order_id")]
    public string? MerchantOrderId { get; set; }

    [JsonProperty("tx_time")]
    public string? TxTime { get; set; }

    [JsonProperty("settled")]
    public string? Settled { get; set; }

    [JsonProperty("entity_id")]
    public string? EntityId { get; set; }

    [JsonProperty("merchant_settlement_utr")]
    public string? MerchantSettlementUtr { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("sale_type")]
    public string? SaleType { get; set; }

    [JsonProperty("customer_name")]
    public string? CustomerName { get; set; }

    [JsonProperty("customer_email")]
    public string? CustomerEmail { get; set; }

    [JsonProperty("customer_phone")]
    public string? CustomerPhone { get; set; }

    [JsonProperty("merchant_vendor_commission")]
    public string? MerchantVendorCommission { get; set; }

    [JsonProperty("split_service_charge")]
    public string? SplitServiceCharge { get; set; }

    [JsonProperty("split_service_tax")]
    public string? SplitServiceTax { get; set; }

    [JsonProperty("pg_service_tax")]
    public string? PgServiceTax { get; set; }

    [JsonProperty("pg_service_charge")]
    public string? PgServiceCharge { get; set; }

    [JsonProperty("pg_charge_postpaid")]
    public string? PgChargePostpaid { get; set; }

    [JsonProperty("merchant_settlement_id")]
    public string? MerchantSettlementId { get; set; }

    [JsonProperty("added_on")]
    public string? AddedOn { get; set; }

    [JsonProperty("tags")]
    public string? Tags { get; set; }

    [JsonProperty("entity_type")]
    public string? EntityType { get; set; }

    [JsonProperty("settlement_initiated_on")]
    public string? SettlementInitiatedOn { get; set; }

    [JsonProperty("settlement_time")]
    public string? SettlementTime { get; set; }

    [JsonProperty("order_splits")]
    public List<ESOrderReconResponseDataInnerOrderSplitsInner>? OrderSplits { get; set; }

    [JsonProperty("eligible_split_balance")]
    public string? EligibleSplitBalance { get; set; }
}
