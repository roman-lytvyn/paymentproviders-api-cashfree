using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Settlement details for a specific order.</summary>
public class OrderSettlementEntity
{
    [JsonProperty("order_details")]
    public OrderSettlementEntityOrderDetails? OrderDetails { get; set; }

    [JsonProperty("payment_details")]
    public OrderSettlementEntityPaymentDetails? PaymentDetails { get; set; }

    [JsonProperty("customer_details")]
    public OrderSettlementEntityCustomerDetails? CustomerDetails { get; set; }

    [JsonProperty("settlement_details")]
    public OrderSettlementEntitySettlementDetails? SettlementDetails { get; set; }
}
