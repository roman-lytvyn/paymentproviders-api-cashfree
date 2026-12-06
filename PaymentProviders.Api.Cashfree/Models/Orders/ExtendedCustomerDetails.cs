using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Recent Customer details associated with the order.</summary>
public class ExtendedCustomerDetails
{
    /// <summary>A unique identifier for the customer. Use alphanumeric values only.</summary>
    [JsonProperty("customer_id")]
    public string? CustomerId { get; set; }

    /// <summary>Customer email address.</summary>
    [JsonProperty("customer_email")]
    public string? CustomerEmail { get; set; }

    /// <summary>Customer phone number.</summary>
    [JsonProperty("customer_phone")]
    public string? CustomerPhone { get; set; }

    /// <summary>Name of the customer.</summary>
    [JsonProperty("customer_name")]
    public string? CustomerName { get; set; }

    /// <summary>Customer identifier at Cashfree. You will get this when you create/get customer.</summary>
    [JsonProperty("customer_uid")]
    public string? CustomerUid { get; set; }
}
