using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class PaymentMethodAppInPaymentsEntityApp
{
    [JsonProperty("channel")]
    public string? Channel { get; set; }

    [JsonProperty("provider")]
    public string? Provider { get; set; }

    [JsonProperty("phone")]
    public string? Phone { get; set; }
}
