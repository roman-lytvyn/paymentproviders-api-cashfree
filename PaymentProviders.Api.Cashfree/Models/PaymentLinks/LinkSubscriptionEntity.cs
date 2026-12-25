using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Payment link subscription object for recurring payments.</summary>
public class LinkSubscriptionEntity
{
    /// <summary>Subscription plan details for recurring payments.</summary>
    [JsonProperty("plan_details")]
    public LinkPlanEntity? PlanDetails { get; set; }

    /// <summary>Indicates whether the authorization amount should be refunded to the customer automatically. Merchants can use this field to specify if the authorized funds should be returned to the customer after authorization of the subscription.</summary>
    [JsonProperty("authorization_amount_refund")]
    public bool? AuthorizationAmountRefund { get; set; }

    /// <summary>Time at which the subscription will expire.</summary>
    [JsonProperty("subscription_expiry_time")]
    public string? SubscriptionExpiryTime { get; set; }

    /// <summary>Time at which the first charge for the subscription will be processed.</summary>
    [JsonProperty("subscription_first_charge_time")]
    public string? SubscriptionFirstChargeTime { get; set; }
}
