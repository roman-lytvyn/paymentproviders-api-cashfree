using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Static Split Response.</summary>
public class StaticSplitResponse
{
    [JsonProperty("active")]
    public bool? Active { get; set; }

    [JsonProperty("terminal_id")]
    public string? TerminalId { get; set; }

    [JsonProperty("terminal_reference_id")]
    public decimal? TerminalReferenceId { get; set; }

    [JsonProperty("product_type")]
    public string? ProductType { get; set; }

    [JsonProperty("scheme")]
    public List<StaticSplitResponseSchemeInner>? Scheme { get; set; }

    [JsonProperty("added_on")]
    public string? AddedOn { get; set; }
}
