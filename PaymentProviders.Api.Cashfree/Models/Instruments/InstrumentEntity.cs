using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Use this API to fetch specific saved card stored for the customer in Cashfree’s Token Vault.</summary>
public class InstrumentEntity
{
    /// <summary>Customer ID that merchant sends during Create Order API, against which the cards are saved for the customer.</summary>
    [JsonProperty("customer_id")]
    public string? CustomerId { get; set; }

    /// <summary>cf_payment_id of the successful transaction done while saving instrument.</summary>
    [JsonProperty("afa_reference")]
    public string? AfaReference { get; set; }

    /// <summary>Identifier for the card saved at Cashfree.</summary>
    [JsonProperty("instrument_id")]
    public string? InstrumentId { get; set; }

    /// <summary>Type of the saved instrument. Available option is <c>card</c>.</summary>
    [JsonProperty("instrument_type")]
    public string? InstrumentType { get; set; }

    /// <summary>Unique identifier for the saved card, used to identify a specific card.</summary>
    [JsonProperty("instrument_uid")]
    public string? InstrumentUid { get; set; }

    /// <summary>Last four digits of actual card number.</summary>
    [JsonProperty("instrument_display")]
    public string? InstrumentDisplay { get; set; }

    /// <summary>Status of the saved instrument. Available options are <c>ACTIVE</c>, <c>INACTIVE</c>.</summary>
    [JsonProperty("instrument_status")]
    public string? InstrumentStatus { get; set; }

    /// <summary>Timestamp at which instrument was saved.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Card instrument meta information.</summary>
    [JsonProperty("instrument_meta")]
    public SavedInstrumentMeta? InstrumentMeta { get; set; }
}
