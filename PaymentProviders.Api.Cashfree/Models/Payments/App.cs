using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>App payment method.</summary>
public class App
{
    /// <summary>Specify the channel through which the payment must be processed.</summary>
    [JsonProperty("channel")]
    public string? Channel { get; set; }

    /// <summary>Specify the provider through which the payment must be processed.</summary>
    /// <seealso cref="AppProvider"/>
    [JsonProperty("provider")]
    public string? Provider { get; set; }

    /// <summary>Customer phone number associated with a wallet for payment.</summary>
    [JsonProperty("phone")]
    public string? Phone { get; set; }
}
