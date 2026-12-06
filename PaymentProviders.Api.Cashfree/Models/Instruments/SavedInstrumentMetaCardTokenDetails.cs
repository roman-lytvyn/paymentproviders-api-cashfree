using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Card token information.</summary>
public class SavedInstrumentMetaCardTokenDetails
{
    /// <summary>The PAR (Primary Account Reference) for the plain card.</summary>
    [JsonProperty("par")]
    public string? Par { get; set; }

    /// <summary>Token expiry month.</summary>
    [JsonProperty("expiry_month")]
    public string? ExpiryMonth { get; set; }

    /// <summary>Token expiry year.</summary>
    [JsonProperty("expiry_year")]
    public string? ExpiryYear { get; set; }
}
