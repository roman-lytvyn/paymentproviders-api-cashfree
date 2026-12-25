using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>cardless EMI query object.</summary>
public class CardlessEMIQueries
{
    /// <summary>OrderId of the order. Either of <c>order_id</c> or <c>amount</c> is mandatory.</summary>
    [JsonProperty("order_id")]
    public string? OrderId { get; set; }

    /// <summary>Amount of the order. OrderId of the order. Either of <c>order_id</c> or <c>amount</c> is mandatory.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>Details of the customer for whom eligibility is being checked.</summary>
    [JsonProperty("customer_details")]
    public CustomerDetailsCardlessEMI? CustomerDetails { get; set; }
}
