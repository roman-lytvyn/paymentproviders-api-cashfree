using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class EligibilityPaymentMethodsEntityEntityDetails
{
    [JsonProperty("payment_method_details")]
    public List<PaymentModeDetails>? PaymentMethodDetails { get; set; }
}
