using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Details of the settlement information.</summary>
public class SplitOrderReconSuccessResponseSettlement
{
    /// <summary>Type of entity. Example: "settlement".</summary>
    [JsonProperty("entity")]
    public string? Entity { get; set; }

    /// <summary>Unique Cashfree settlement ID.</summary>
    [JsonProperty("cf_settlement_id")]
    public long? CfSettlementId { get; set; }

    /// <summary>Unique Cashfree payment ID associated with the order.</summary>
    [JsonProperty("cf_payment_id")]
    public long? CfPaymentId { get; set; }

    /// <summary>Unique identifier for the order.</summary>
    [JsonProperty("order_id")]
    public string? OrderId { get; set; }

    /// <summary>Currency of the order. Example: "INR".</summary>
    [JsonProperty("order_currency")]
    public string? OrderCurrency { get; set; }

    /// <summary>Unique transfer ID if available, otherwise null.</summary>
    [JsonProperty("transfer_id")]
    public string? TransferId { get; set; }

    /// <summary>Total amount of the order.</summary>
    [JsonProperty("order_amount")]
    public decimal? OrderAmount { get; set; }

    /// <summary>Service charge for the order.</summary>
    [JsonProperty("service_charge")]
    public decimal? ServiceCharge { get; set; }

    /// <summary>Service tax for the order.</summary>
    [JsonProperty("service_tax")]
    public decimal? ServiceTax { get; set; }

    /// <summary>Amount to be settled after charges and tax.</summary>
    [JsonProperty("settlement_amount")]
    public decimal? SettlementAmount { get; set; }

    /// <summary>Currency of the settlement. Example: "INR".</summary>
    [JsonProperty("settlement_currency")]
    public string? SettlementCurrency { get; set; }

    /// <summary>UTR (Unique Transaction Reference) for the transfer if available, otherwise null.</summary>
    [JsonProperty("transfer_utr")]
    public string? TransferUtr { get; set; }

    /// <summary>Time of transfer if available, otherwise null.</summary>
    [JsonProperty("transfer_time")]
    public string? TransferTime { get; set; }

    /// <summary>Timestamp when payment was made.</summary>
    [JsonProperty("payment_time")]
    public string? PaymentTime { get; set; }
}
