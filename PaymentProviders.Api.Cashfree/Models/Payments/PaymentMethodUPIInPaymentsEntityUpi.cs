using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class PaymentMethodUPIInPaymentsEntityUpi
{
    [JsonProperty("channel")]
    public string? Channel { get; set; }

    [JsonProperty("upi_id")]
    public string? UpiId { get; set; }

    [JsonProperty("upi_payer_ifsc")]
    public string? UpiPayerIfsc { get; set; }

    [JsonProperty("upi_payer_account_number")]
    public string? UpiPayerAccountNumber { get; set; }
}
