using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class OrderSettlementEntityCustomerDetails
{
    /// <summary>Unique ID of the customer.</summary>
    [JsonProperty("customer_id")]
    public string? CustomerId { get; set; }

    /// <summary>Name of the customer.</summary>
    [JsonProperty("customer_name")]
    public string? CustomerName { get; set; }

    /// <summary>Phone number of the customer.</summary>
    [JsonProperty("customer_phone")]
    public string? CustomerPhone { get; set; }

    /// <summary>Email address of the customer.</summary>
    [JsonProperty("customer_email")]
    public string? CustomerEmail { get; set; }
}
