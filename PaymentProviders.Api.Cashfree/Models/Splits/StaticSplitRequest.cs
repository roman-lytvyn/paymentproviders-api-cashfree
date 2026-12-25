using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Static Split Request.</summary>
public class StaticSplitRequest
{
    /// <summary>Specify if the split is to be active or not. Possible values: true/false.</summary>
    [JsonProperty("active")]
    public bool? Active { get; set; }

    /// <summary>For Subscription payments, the subscription reference ID is to be shared as the terminal ID. Incase for Payment Gateway terminal ID is non-mandatory. Mention as 0 if not applicable.</summary>
    [JsonProperty("terminal_id")]
    public string? TerminalId { get; set; }

    /// <summary>You can share additional information using the reference ID.</summary>
    [JsonProperty("terminal_reference_id")]
    public decimal? TerminalReferenceId { get; set; }

    /// <summary>Specify the product for which the split should be created. If you want split to be created for Payment Gateway pass value as "PG". If you want split to be created for Subscription, pass value as "SBC". Accepted values - "STATIC_QR", "SBC", "PG", "EPOS".</summary>
    [JsonProperty("product_type")]
    public string? ProductType { get; set; }

    /// <summary>Provide the split scheme details.</summary>
    [JsonProperty("scheme")]
    public List<StaticSplitRequestSchemeInner>? Scheme { get; set; }
}
