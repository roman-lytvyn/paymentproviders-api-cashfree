using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Split After Payment Request.</summary>
public class SplitAfterPaymentRequest
{
    /// <summary>Specify the vendors order split details.</summary>
    [JsonProperty("split")]
    public List<SplitAfterPaymentRequestSplitInner>? Split { get; set; }

    /// <summary>Specify if you want to end the split or continue creating further splits in future.</summary>
    [JsonProperty("disable_split")]
    public bool? DisableSplit { get; set; }
}
