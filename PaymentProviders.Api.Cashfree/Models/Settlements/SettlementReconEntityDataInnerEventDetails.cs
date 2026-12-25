using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class SettlementReconEntityDataInnerEventDetails
{
    /// <summary>Unique ID associated with the event.</summary>
    [JsonProperty("event_id")]
    public string? EventId { get; set; }

    /// <summary>The event type can be PAYMENT, REFUND, REFUND_REVERSAL, DISPUTE, DISPUTE_REVERSAL, CHARGEBACK, CHARGEBACK_REVERSAL, OTHER_ADJUSTMENT.</summary>
    [JsonProperty("event_type")]
    public string? EventType { get; set; }

    /// <summary>Amount that is part of the settlement corresponding to the event.</summary>
    [JsonProperty("event_settlement_amount")]
    public decimal? EventSettlementAmount { get; set; }

    /// <summary>Amount corresponding to the event. Example, refund amount, dispute amount, payment amount, etc.</summary>
    [JsonProperty("event_amount")]
    public decimal? EventAmount { get; set; }

    /// <summary>Indicates if it is CREDIT/DEBIT sale.</summary>
    [JsonProperty("sale_type")]
    public string? SaleType { get; set; }

    /// <summary>Status of the event. Example - SUCCESS, FAILED, PENDING, CANCELLED.</summary>
    [JsonProperty("event_status")]
    public string? EventStatus { get; set; }

    /// <summary>Recon.</summary>
    [JsonProperty("entity")]
    public string? Entity { get; set; }

    /// <summary>Time associated with the event. Example, transaction time, dispute initiation time.</summary>
    [JsonProperty("event_time")]
    public string? EventTime { get; set; }

    /// <summary>Currency type - INR.</summary>
    [JsonProperty("event_currency")]
    public string? EventCurrency { get; set; }

    /// <summary>Service charge for above event_type.</summary>
    [JsonProperty("event_service_charge")]
    public decimal? EventServiceCharge { get; set; }

    /// <summary>Service tax for above event_type.</summary>
    [JsonProperty("event_service_tax")]
    public decimal? EventServiceTax { get; set; }

    /// <summary>Remarks for above event_type.</summary>
    [JsonProperty("event_remarks")]
    public string? EventRemarks { get; set; }
}
