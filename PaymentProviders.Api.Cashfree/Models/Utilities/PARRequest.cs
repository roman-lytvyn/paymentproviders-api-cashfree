using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class PARRequest
{
    /// <summary>The card number, containing 15 to 19 numeric digits without spaces or special characters.</summary>
    [JsonProperty("card_number")]
    public string? CardNumber { get; set; }

    /// <summary>The Card Verification Value (CVV), a 3-digit code for most cards (Visa, Mastercard) and a 4-digit code for American Express, used for transaction authentication.</summary>
    [JsonProperty("card_cvv")]
    public string? CardCvv { get; set; }

    /// <summary>The two-digit expiry month (01-12), indicating when the card will expire.</summary>
    [JsonProperty("card_expiry_mm")]
    public string? CardExpiryMm { get; set; }

    /// <summary>The two-digit expiry year, representing the last two digits of the card’s expiration year.</summary>
    [JsonProperty("card_expiry_yy")]
    public string? CardExpiryYy { get; set; }

    /// <summary>Specifies the type of card, with the only accepted value being <c>PLAIN_CARD</c>.</summary>
    [JsonProperty("card_type")]
    public string? CardType { get; set; }
}
