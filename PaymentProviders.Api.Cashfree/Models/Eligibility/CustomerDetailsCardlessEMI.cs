using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Details of the customer for whom eligibility is being checked.</summary>
public class CustomerDetailsCardlessEMI
{
    /// <summary>Phone Number of the customer.</summary>
    [JsonProperty("customer_phone")]
    public string? CustomerPhone { get; set; }
}
