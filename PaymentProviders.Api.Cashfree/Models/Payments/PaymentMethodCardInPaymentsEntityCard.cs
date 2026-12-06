using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class PaymentMethodCardInPaymentsEntityCard
{
    /// <summary>The requested channel, can be <c>link</c> or <c>post</c>.</summary>
    [JsonProperty("channel")]
    public string? Channel { get; set; }

    /// <summary>The last four digits of the customer's card number. For external token transactions or external Alt ID transactions, this value is passed only when the merchant includes <c>card_display</c> in the Order Pay API request.</summary>
    [JsonProperty("card_number")]
    public string? CardNumber { get; set; }

    /// <summary>The card scheme or network of the card. For example, <c>visa</c>, <c>mastercard</c>, <c>rupay</c>, <c>amex</c>, or <c>diners</c>.</summary>
    [JsonProperty("card_network")]
    public string? CardNetwork { get; set; }

    /// <summary>The type of card. For example, <c>credit_card</c>, <c>debit_card</c>, or <c>prepaid_card</c>.</summary>
    [JsonProperty("card_type")]
    public string? CardType { get; set; }

    /// <summary>The sub-type of card. <c>R</c> is Retail card, <c>P</c> is Premium card, <c>C</c> is Corporate card.</summary>
    [JsonProperty("card_sub_type")]
    public string? CardSubType { get; set; }

    /// <summary>The issuing country of the card. For example, <c>IN</c>.</summary>
    [JsonProperty("card_country")]
    public string? CardCountry { get; set; }

    /// <summary>The issuing bank of the card. For example, <c>HDFC BANK</c>, <c>AXIS BANK</c>, or <c>ICICI BANK</c>.</summary>
    [JsonProperty("card_bank_name")]
    public string? CardBankName { get; set; }

    /// <summary>The authentication reference ID provided by the respective card network.</summary>
    [JsonProperty("card_network_reference_id")]
    public string? CardNetworkReferenceId { get; set; }

    /// <summary>The identifier for the card saved at Cashfree. This value is sent only for CF token transactions.</summary>
    [JsonProperty("instrument_id")]
    public string? InstrumentId { get; set; }
}
