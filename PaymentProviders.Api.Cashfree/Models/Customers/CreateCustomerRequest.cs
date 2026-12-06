using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Request body to create a customer at Cashfree.</summary>
public class CreateCustomerRequest
{
    /// <summary>Customer Phone Number.</summary>
    [JsonProperty("customer_phone")]
    public string? CustomerPhone { get; set; }

    /// <summary>Customer Email.</summary>
    [JsonProperty("customer_email")]
    public string? CustomerEmail { get; set; }

    /// <summary>Customer Name.</summary>
    [JsonProperty("customer_name")]
    public string? CustomerName { get; set; }
}
