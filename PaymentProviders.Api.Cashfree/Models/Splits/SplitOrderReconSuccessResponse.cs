using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Split Order Reconciliation Request Body.</summary>
public class SplitOrderReconSuccessResponse
{
    /// <summary>Details of the settlement information.</summary>
    [JsonProperty("settlement")]
    public SplitOrderReconSuccessResponseSettlement? Settlement { get; set; }

    /// <summary>List of refunds associated with the order, if any.</summary>
    [JsonProperty("refunds")]
    public List<Dictionary<string, dynamic>>? Refunds { get; set; }

    /// <summary>List of vendor settlements associated with the split settlement.</summary>
    [JsonProperty("vendors")]
    public List<SplitOrderReconSuccessResponseVendorsInner>? Vendors { get; set; }
}
