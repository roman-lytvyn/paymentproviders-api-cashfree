using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Payment method for card EMI.</summary>
public class CardEMI
{
    /// <summary>The channel for card payments will always be "link".</summary>
    [JsonProperty("channel")]
    public string? Channel { get; set; }

    /// <summary>Customer card number.</summary>
    [JsonProperty("card_number")]
    public string? CardNumber { get; set; }

    /// <summary>Customer name mentioned on the card.</summary>
    [JsonProperty("card_holder_name")]
    public string? CardHolderName { get; set; }

    /// <summary>Card expiry month.</summary>
    [JsonProperty("card_expiry_mm")]
    public string? CardExpiryMm { get; set; }

    /// <summary>Card expiry year.</summary>
    [JsonProperty("card_expiry_yy")]
    public string? CardExpiryYy { get; set; }

    /// <summary>CVV mentioned on the card.</summary>
    [JsonProperty("card_cvv")]
    public string? CardCvv { get; set; }

    /// <summary>Card alias as returned by Cashfree Vault API.</summary>
    [JsonProperty("card_alias")]
    public string? CardAlias { get; set; }

    /// <summary>Card bank name, required for EMI payments. This is the bank user has selected for EMI. One of ["hdfc, "kotak", "icici", "rbl", "bob", "standard chartered", "axis", "au", "yes", "sbi", "fed", "hsbc", "citi", "amex"].</summary>
    /// <seealso cref="CardEMICardBankName"/>
    [JsonProperty("card_bank_name")]
    public string? CardBankName { get; set; }

    /// <summary>EMI tenure selected by the user.</summary>
    [JsonProperty("emi_tenure")]
    public long? EmiTenure { get; set; }
}
