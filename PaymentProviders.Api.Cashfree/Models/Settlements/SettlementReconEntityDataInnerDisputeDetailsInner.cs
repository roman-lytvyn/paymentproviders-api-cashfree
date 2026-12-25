using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class SettlementReconEntityDataInnerDisputeDetailsInner
{
    /// <summary>Specifies whether the dispute was closed in favor of the merchant or customer. Possible values - Merchant, Customer.</summary>
    [JsonProperty("closed_in_favor_of")]
    public string? ClosedInFavorOf { get; set; }

    /// <summary>Date and time when the dispute was resolved.</summary>
    [JsonProperty("dispute_resolved_on")]
    public string? DisputeResolvedOn { get; set; }

    /// <summary>Category of the dispute - Dispute code and the reason for dispute is shown.</summary>
    [JsonProperty("dispute_category")]
    public string? DisputeCategory { get; set; }

    /// <summary>Note regarding the dispute.</summary>
    [JsonProperty("dispute_note")]
    public string? DisputeNote { get; set; }

    /// <summary>Date and time when the dispute case was resolved.</summary>
    [JsonProperty("resolved_on")]
    public string? ResolvedOn { get; set; }
}
