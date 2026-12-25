using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class OrderDetailsInDisputesEntity
{
    [JsonProperty("order_id")]
    public string? OrderId { get; set; }

    [JsonProperty("order_currency")]
    public string? OrderCurrency { get; set; }

    [JsonProperty("order_amount")]
    public decimal? OrderAmount { get; set; }

    [JsonProperty("cf_payment_id")]
    public string? CfPaymentId { get; set; }

    [JsonProperty("payment_currency")]
    public string? PaymentCurrency { get; set; }

    [JsonProperty("payment_amount")]
    public decimal? PaymentAmount { get; set; }
}
