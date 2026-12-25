using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>payment gateway details present in the webhook response.</summary>
public class PaymentGatewayDetails
{
    [JsonProperty("gateway_name")]
    public string? GatewayName { get; set; }

    [JsonProperty("gateway_order_id")]
    public string? GatewayOrderId { get; set; }

    [JsonProperty("gateway_payment_id")]
    public string? GatewayPaymentId { get; set; }

    [JsonProperty("gateway_order_reference_id")]
    public string? GatewayOrderReferenceId { get; set; }

    [JsonProperty("gateway_status_code")]
    public string? GatewayStatusCode { get; set; }

    [JsonProperty("gateway_settlement")]
    public string? GatewaySettlement { get; set; }

    [JsonProperty("gateway_reference_name")]
    public string? GatewayReferenceName { get; set; }
}
