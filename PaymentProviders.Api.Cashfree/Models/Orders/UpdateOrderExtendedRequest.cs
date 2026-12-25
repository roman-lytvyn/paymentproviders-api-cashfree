using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Request body to update extended data related to order.</summary>
public class UpdateOrderExtendedRequest
{
    /// <summary>Shipment details, such as the tracking company, tracking number, and tracking URLs, associated with the shipping of an order. Either <c>shipment_details</c> or <c>order_delivery_status</c> is required.</summary>
    [JsonProperty("shipment_details")]
    public List<ShipmentDetails>? ShipmentDetails { get; set; }

    /// <summary>Order delivery Status associated with order.</summary>
    [JsonProperty("order_delivery_status")]
    public OrderDeliveryStatus? OrderDeliveryStatus { get; set; }
}
