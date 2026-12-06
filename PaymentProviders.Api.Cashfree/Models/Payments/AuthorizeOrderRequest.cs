using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Request to capture or void transaction.</summary>
public class AuthorizeOrderRequest
{
    /// <summary>Type of authorisation to run. Available options are <c>CAPTURE</c>, <c>VOID</c>.</summary>
    [JsonProperty("action")]
    public string? Action { get; set; }

    /// <summary>The amount you want to capture. This is required only when action is <c>CAPTURE</c>.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }
}
