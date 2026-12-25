using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class CustomerDetailsInDisputesEntity
{
    [JsonProperty("customer_name")]
    public string? CustomerName { get; set; }

    [JsonProperty("customer_phone")]
    public string? CustomerPhone { get; set; }

    [JsonProperty("customer_email")]
    public string? CustomerEmail { get; set; }
}
