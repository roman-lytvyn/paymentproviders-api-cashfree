using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Complete object for the authorize only api that uses authorization data object.</summary>
public class PayOrderAuthorizeOnlyRequest
{
    [JsonProperty("payment_session_id")]
    public string? PaymentSessionId { get; set; }

    /// <summary>Details required for authorization, received in authentication response from processor.</summary>
    [JsonProperty("authorization_data")]
    public PayOrderAuthorizeOnlyRequestAuthorizationData? AuthorizationData { get; set; }
}
