using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Success response for PAR by providing plain card details.</summary>
public class PGCreatePAR200Response
{
    /// <summary>PAR for plain card sent in request.</summary>
    [JsonProperty("par")]
    public string? Par { get; set; }
}
