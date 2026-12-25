using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>The card payment object can be used to make payments using a plain card, a card saved with Cashfree, an externally saved card, or an external Alt ID for guest checkout transactions. Refer to the examples in the Sample Request section for different payloads, and refer Token Vault for more details on tokenisation.</summary>
public class Card
{
    /// <summary>The channel for card payments can be "link" or "post". Use "post" to request Native OTP authentication, where the merchant must render the Native OTP UI to collect the OTP. Otherwise, use link for the redirection flow.</summary>
    /// <seealso cref="CardChannel"/>
    [JsonProperty("channel")]
    public string? Channel { get; set; }

    /// <summary>Customer’s card number for plain card transactions, or token number for external token transactions, or Alt ID number for external Alt ID transactions.</summary>
    [JsonProperty("card_number")]
    public string? CardNumber { get; set; }

    /// <summary>Name on the customer’s card. Optional for external token or external Alt ID transactions.</summary>
    [JsonProperty("card_holder_name")]
    public string? CardHolderName { get; set; }

    /// <summary>Card expiry month for plain card transactions, or token expiry month for external token transactions, or Alt ID expiry month for external Alt ID transactions.</summary>
    [JsonProperty("card_expiry_mm")]
    public string? CardExpiryMm { get; set; }

    /// <summary>Card expiry year for plain card transactions, or token expiry year for external token transactions and Alt ID expiry year for external Alt ID transactions.</summary>
    [JsonProperty("card_expiry_yy")]
    public string? CardExpiryYy { get; set; }

    /// <summary>CVV mentioned on the card. Mandatory for plain card and external Alt ID transactions; optional for saved card transactions.</summary>
    [JsonProperty("card_cvv")]
    public string? CardCvv { get; set; }

    /// <summary>Instrument ID of the saved card, as received in response from Fetch All Saved Card Instrument API. Required only when making payments using cards saved with Cashfree.</summary>
    [JsonProperty("instrument_id")]
    public string? InstrumentId { get; set; }

    /// <summary>Cryptogram received from the card network. Required only for external token or external Alt ID transactions; provided by the merchant’s token requestor.</summary>
    [JsonProperty("cryptogram")]
    public string? Cryptogram { get; set; }

    /// <summary>Token Requestor ID (TRID) issued by the respective card network. Required only for external token transactions; provided by the merchant’s token requestor.</summary>
    [JsonProperty("token_requestor_id")]
    public string? TokenRequestorId { get; set; }

    /// <summary>Token Reference ID, required only for external Alt ID transactions for Diners; provided by the merchant’s token requestor.</summary>
    [JsonProperty("token_reference_id")]
    public string? TokenReferenceId { get; set; }

    /// <summary>Token type enum. Mandatory only for external Alt ID transactions.</summary>
    [JsonProperty("token_type")]
    public string? TokenType { get; set; }

    /// <summary>Last 4 digits of original card number, required only for external token or external Alt ID transactions, used for bookkeeping purposes.</summary>
    [JsonProperty("card_display")]
    public string? CardDisplay { get; set; }

    /// <summary>One of ["Kotak", "ICICI", "RBL", "BOB", "Standard Chartered"]. Card bank name, required for EMI payments. This is the bank user has selected for EMI.</summary>
    /// <seealso cref="CardCardBankName"/>
    [JsonProperty("card_bank_name")]
    public string? CardBankName { get; set; }

    /// <summary>First line of the address.</summary>
    [JsonProperty("address_line_one")]
    public string? AddressLineOne { get; set; }

    /// <summary>Second line of the address.</summary>
    [JsonProperty("address_line_two")]
    public string? AddressLineTwo { get; set; }

    /// <summary>City Name.</summary>
    [JsonProperty("city")]
    public string? City { get; set; }

    /// <summary>Pin Code/Zip Code.</summary>
    [JsonProperty("zip_code")]
    public string? ZipCode { get; set; }

    /// <summary>Country Name.</summary>
    [JsonProperty("country")]
    public string? Country { get; set; }

    /// <summary>Country Code. Should be in ISO 2 format (ie. US for United States).</summary>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>State Name.</summary>
    [JsonProperty("state")]
    public string? State { get; set; }

    /// <summary>State Code. Should be in ISO 2 format (ie. FL for Florida).</summary>
    [JsonProperty("state_code")]
    public string? StateCode { get; set; }

    /// <summary>EMI tenure selected by the user.</summary>
    [JsonProperty("emi_tenure")]
    public long? EmiTenure { get; set; }

    /// <summary>Par received from network.</summary>
    [JsonProperty("par")]
    public string? Par { get; set; }
}
