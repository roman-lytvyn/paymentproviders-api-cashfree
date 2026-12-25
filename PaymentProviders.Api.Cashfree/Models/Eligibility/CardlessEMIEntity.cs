using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>cardless EMI object.</summary>
public class CardlessEMIEntity
{
    [JsonProperty("payment_method")]
    public string? PaymentMethod { get; set; }

    [JsonProperty("emi_plans")]
    public List<EMIPlansArray>? EmiPlans { get; set; }
}
