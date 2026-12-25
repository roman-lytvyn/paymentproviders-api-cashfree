using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class SettlementReconEntityDataInner
{
    [JsonProperty("event_details")]
    public SettlementReconEntityDataInnerEventDetails? EventDetails { get; set; }

    [JsonProperty("order_details")]
    public SettlementReconEntityDataInnerOrderDetails? OrderDetails { get; set; }

    [JsonProperty("customer_details")]
    public SettlementReconEntityDataInnerCustomerDetails? CustomerDetails { get; set; }

    [JsonProperty("payment_details")]
    public SettlementReconEntityDataInnerPaymentDetails? PaymentDetails { get; set; }

    [JsonProperty("settlement_details")]
    public SettlementReconEntityDataInnerSettlementDetails? SettlementDetails { get; set; }

    /// <summary>List of disputes linked to this event.</summary>
    [JsonProperty("dispute_details")]
    public List<SettlementReconEntityDataInnerDisputeDetailsInner>? DisputeDetails { get; set; }

    /// <summary>List of refunds linked to this event.</summary>
    [JsonProperty("refund_details")]
    public List<ReconEntityDataInnerRefundDetails>? RefundDetails { get; set; }
}
