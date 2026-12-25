using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class PayOrderRequest
{
    /// <summary>Unique identifier for the payment session, returned in the response of the Create Order API.</summary>
    [JsonProperty("payment_session_id")]
    public string? PaymentSessionId { get; set; }

    [JsonProperty("payment_method")]
    public PayOrderRequestPaymentMethod? PaymentMethod { get; set; }

    /// <summary>Send as true if the customer has given consent to save or tokenise the card; otherwise, send as false.</summary>
    [JsonProperty("save_instrument")]
    public bool? SaveInstrument { get; set; }

    /// <summary>This is required if any offers needs to be applied to the order.</summary>
    [JsonProperty("offer_id")]
    public string? OfferId { get; set; }
}
