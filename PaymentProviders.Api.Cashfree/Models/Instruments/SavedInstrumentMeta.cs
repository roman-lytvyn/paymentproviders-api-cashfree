using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Card instrument meta information.</summary>
public class SavedInstrumentMeta
{
    /// <summary>Card scheme/network of the saved card. Available options are <c>visa</c>, <c>mastercard</c>, <c>rupay</c>, <c>amex</c>, and <c>diners</c>.</summary>
    [JsonProperty("card_network")]
    public string? CardNetwork { get; set; }

    /// <summary>Issuing bank name of the saved card. For example, <c>HDFC BANK</c>, <c>AXIS BANK</c>, or <c>ICICI BANK</c>.</summary>
    [JsonProperty("card_bank_name")]
    public string? CardBankName { get; set; }

    /// <summary>Issuing country of the saved card. For example, <c>IN</c>.</summary>
    [JsonProperty("card_country")]
    public string? CardCountry { get; set; }

    /// <summary>Type of the saved card. Available options are <c>credit_card</c>, <c>debit_card</c>, and <c>prepaid_card</c>.</summary>
    [JsonProperty("card_type")]
    public string? CardType { get; set; }

    /// <summary>Subtype of the saved card. R indicates retail, P indicates premium, and C indicates corporate. Available options are <c>R</c>, <c>P</c>, and <c>C</c>.</summary>
    [JsonProperty("card_sub_type")]
    public string? CardSubType { get; set; }

    /// <summary>Card token information.</summary>
    [JsonProperty("card_token_details")]
    public SavedInstrumentMetaCardTokenDetails? CardTokenDetails { get; set; }
}
