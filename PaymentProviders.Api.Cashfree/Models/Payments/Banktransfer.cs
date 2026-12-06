using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Bank transfer payment method.</summary>
public class Banktransfer
{
    /// <summary>The channel for bank transfer is always <c>link</c>.</summary>
    [JsonProperty("channel")]
    public string? Channel { get; set; }
}
