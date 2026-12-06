using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class PaymentEntityPaymentSurcharge
{
    [JsonProperty("payment_surcharge_service_charge")]
    public decimal? PaymentSurchargeServiceCharge { get; set; }

    [JsonProperty("payment_surcharge_service_tax")]
    public decimal? PaymentSurchargeServiceTax { get; set; }
}
