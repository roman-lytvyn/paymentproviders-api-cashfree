using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class DisputesEntity
{
    [JsonProperty("dispute_id")]
    public long? DisputeId { get; set; }

    /// <seealso cref="DisputesEntityDisputeType"/>
    [JsonProperty("dispute_type")]
    public string? DisputeType { get; set; }

    [JsonProperty("reason_code")]
    public string? ReasonCode { get; set; }

    [JsonProperty("reason_description")]
    public string? ReasonDescription { get; set; }

    /// <summary>Dispute amount may differ from transaction amount for partial cases.</summary>
    [JsonProperty("dispute_amount")]
    public decimal? DisputeAmount { get; set; }

    /// <summary>Dispute amount currency for a dispute.</summary>
    [JsonProperty("dispute_amount_currency")]
    public string? DisputeAmountCurrency { get; set; }

    /// <summary>This is the time when the dispute was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>This is the time by which evidence should be submitted to contest the dispute.</summary>
    [JsonProperty("respond_by")]
    public string? RespondBy { get; set; }

    /// <summary>This is the time when the dispute case was updated.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }

    /// <summary>This is the time when the dispute case was closed.</summary>
    [JsonProperty("resolved_at")]
    public string? ResolvedAt { get; set; }

    /// <seealso cref="DisputesEntityDisputeStatus"/>
    [JsonProperty("dispute_status")]
    public string? DisputeStatus { get; set; }

    [JsonProperty("cf_dispute_remarks")]
    public string? CfDisputeRemarks { get; set; }

    [JsonProperty("preferred_evidence")]
    public List<EvidencesToContestDispute>? PreferredEvidence { get; set; }

    [JsonProperty("dispute_evidence")]
    public List<Evidence>? DisputeEvidence { get; set; }

    [JsonProperty("order_details")]
    public OrderDetailsInDisputesEntity? OrderDetails { get; set; }

    [JsonProperty("customer_details")]
    public CustomerDetailsInDisputesEntity? CustomerDetails { get; set; }
}
