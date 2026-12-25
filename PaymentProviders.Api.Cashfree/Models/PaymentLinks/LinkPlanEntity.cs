using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Subscription plan details for recurring payments.</summary>
public class LinkPlanEntity
{
    /// <summary>Unique ID to identify the plan. Only alpha-numerics, dot, hyphen and underscore allowed.</summary>
    [JsonProperty("plan_id")]
    public string? PlanId { get; set; }

    /// <summary>Name of the plan.</summary>
    [JsonProperty("plan_name")]
    public string? PlanName { get; set; }

    /// <summary>Type of the plan. Possible values - PERIODIC, ON_DEMAND.</summary>
    [JsonProperty("plan_type")]
    public string? PlanType { get; set; }

    /// <summary>Currency of the plan.</summary>
    [JsonProperty("plan_currency")]
    public string? PlanCurrency { get; set; }

    /// <summary>The amount to be charged for PERIODIC plan. This is a conditional parameter, only required for PERIODIC plans.</summary>
    [JsonProperty("plan_amount")]
    public decimal? PlanAmount { get; set; }

    /// <summary>Maximum amount for the plan.</summary>
    [JsonProperty("plan_max_amount")]
    public decimal? PlanMaxAmount { get; set; }

    /// <summary>Maximum number of payment cycles for the plan.</summary>
    [JsonProperty("plan_max_cycles")]
    public long? PlanMaxCycles { get; set; }

    /// <summary>Number of billing cycles between charges.</summary>
    [JsonProperty("plan_intervals")]
    public long? PlanIntervals { get; set; }

    /// <summary>Interval type for the plan. Possible values - DAY, WEEK, MONTH, YEAR.</summary>
    [JsonProperty("plan_interval_type")]
    public string? PlanIntervalType { get; set; }

    /// <summary>Note for the plan.</summary>
    [JsonProperty("plan_note")]
    public string? PlanNote { get; set; }
}
