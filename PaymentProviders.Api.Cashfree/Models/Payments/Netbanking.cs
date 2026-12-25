using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Netbanking payment method request body.</summary>
public class Netbanking
{
    /// <summary>The channel for netbanking will always be <c>link</c>.</summary>
    [JsonProperty("channel")]
    public string? Channel { get; set; }

    /// <summary>Bank code.</summary>
    [JsonProperty("netbanking_bank_code")]
    public long? NetbankingBankCode { get; set; }

    /// <summary>String code for bank.</summary>
    [JsonProperty("netbanking_bank_name")]
    public string? NetbankingBankName { get; set; }
}
