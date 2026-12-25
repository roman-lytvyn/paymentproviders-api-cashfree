using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class ReconEntityDataInner
{
    [JsonProperty("event_details")]
    public ReconEntityDataInnerEventDetails? EventDetails { get; set; }

    [JsonProperty("order_details")]
    public ReconEntityDataInnerOrderDetails? OrderDetails { get; set; }

    [JsonProperty("customer_details")]
    public ReconEntityDataInnerCustomerDetails? CustomerDetails { get; set; }

    [JsonProperty("payment_details")]
    public ReconEntityDataInnerPaymentDetails? PaymentDetails { get; set; }

    [JsonProperty("settlement_details")]
    public ReconEntityDataInnerSettlementDetails? SettlementDetails { get; set; }

    [JsonProperty("dispute_details")]
    public ReconEntityDataInnerDisputeDetails? DisputeDetails { get; set; }

    [JsonProperty("refund_details")]
    public ReconEntityDataInnerRefundDetails? RefundDetails { get; set; }
}
