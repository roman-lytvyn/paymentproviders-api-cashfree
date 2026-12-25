using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class GetCardBinResponseSchema
{
    /// <summary>Issuing bank name of the card. For example <c>hdfc bank</c>, <c>icici bank</c>, <c>axis bank</c>.</summary>
    [JsonProperty("bank_name")]
    public string? BankName { get; set; }

    /// <summary>Issuing country of the card. For example <c>in</c>, <c>us</c>.</summary>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>Card scheme/network of the card. For example <c>visa</c>, <c>mastercard</c>, <c>rupay</c>, <c>amex</c>, <c>diners</c>.</summary>
    [JsonProperty("scheme")]
    public string? Scheme { get; set; }

    /// <summary>Sub-type of card. Available options are <c>retail</c>, <c>premium</c> and <c>corporate</c>.</summary>
    [JsonProperty("sub_type")]
    public string? SubType { get; set; }

    /// <summary>Type of card. Available options are <c>credit</c>, <c>debit</c> and <c>prepaid</c>.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
