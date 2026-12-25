using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class PaymentMethodCardEMIInPaymentsEntityEmiEmiDetails
{
    [JsonProperty("emi_amount")]
    public decimal? EmiAmount { get; set; }

    [JsonProperty("emi_tenure")]
    public decimal? EmiTenure { get; set; }

    [JsonProperty("emi_interest")]
    public decimal? EmiInterest { get; set; }
}
