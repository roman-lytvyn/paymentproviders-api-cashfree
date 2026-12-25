using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class PayOrderRequestPaymentMethod
{
    /// <summary>The card payment object can be used to make payments using a plain card, a card saved with Cashfree, an externally saved card, or an external Alt ID for guest checkout transactions. Refer to the examples in the Sample Request section for different payloads, and refer Token Vault for more details on tokenisation.</summary>
    [JsonProperty("card")]
    public Card? Card { get; set; }

    /// <summary>UPI collect payment method object.</summary>
    [JsonProperty("upi")]
    public Upi? Upi { get; set; }

    /// <summary>Netbanking payment method request body.</summary>
    [JsonProperty("netbanking")]
    public Netbanking? Netbanking { get; set; }

    /// <summary>App payment method.</summary>
    [JsonProperty("app")]
    public App? App { get; set; }

    /// <summary>Payment method for card EMI.</summary>
    [JsonProperty("emi")]
    public CardEMI? Emi { get; set; }

    /// <summary>Request body for cardless EMI payment method.</summary>
    [JsonProperty("cardless_emi")]
    public CardlessEMI? CardlessEmi { get; set; }

    /// <summary>Paylater payment method.</summary>
    [JsonProperty("paylater")]
    public Paylater? Paylater { get; set; }

    /// <summary>Bank transfer payment method.</summary>
    [JsonProperty("banktransfer")]
    public Banktransfer? Banktransfer { get; set; }
}
