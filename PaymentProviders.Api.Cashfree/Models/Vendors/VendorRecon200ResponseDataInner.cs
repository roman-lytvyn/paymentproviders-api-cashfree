using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class VendorRecon200ResponseDataInner
{
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    [JsonProperty("settlement_eligibility_time")]
    public string? SettlementEligibilityTime { get; set; }

    [JsonProperty("merchant_order_id")]
    public string? MerchantOrderId { get; set; }

    [JsonProperty("tx_time")]
    public string? TxTime { get; set; }

    [JsonProperty("settlement_id")]
    public long? SettlementId { get; set; }

    [JsonProperty("settled")]
    public bool? Settled { get; set; }

    [JsonProperty("fee")]
    public string? Fee { get; set; }

    [JsonProperty("tax")]
    public string? Tax { get; set; }

    [JsonProperty("entity_id")]
    public string? EntityId { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("merchant_vendor_id")]
    public string? MerchantVendorId { get; set; }

    [JsonProperty("added_on_time")]
    public string? AddedOnTime { get; set; }

    [JsonProperty("settlement_time")]
    public string? SettlementTime { get; set; }

    [JsonProperty("settlement_utr")]
    public string? SettlementUtr { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("debit")]
    public string? Debit { get; set; }

    [JsonProperty("credit")]
    public string? Credit { get; set; }

    [JsonProperty("refund_arn")]
    public string? RefundArn { get; set; }
}
