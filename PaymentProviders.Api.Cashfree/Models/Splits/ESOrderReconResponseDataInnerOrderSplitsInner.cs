using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class ESOrderReconResponseDataInnerOrderSplitsInner
{
    [JsonProperty("split")]
    public List<ESOrderReconResponseDataInnerOrderSplitsInnerSplitInner>? Split { get; set; }

    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }
}
