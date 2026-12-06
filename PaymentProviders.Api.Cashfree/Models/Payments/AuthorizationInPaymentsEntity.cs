using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>If preauth enabled for account you will get this body.</summary>
public class AuthorizationInPaymentsEntity
{
    /// <summary>One of CAPTURE or VOID.</summary>
    /// <seealso cref="AuthorizationInPaymentsEntityAction"/>
    [JsonProperty("action")]
    public string? Action { get; set; }

    /// <summary>One of SUCCESS or PENDING.</summary>
    /// <seealso cref="AuthorizationInPaymentsEntityStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The captured amount for this authorization request.</summary>
    [JsonProperty("captured_amount")]
    public decimal? CapturedAmount { get; set; }

    /// <summary>Start time of this authorization hold (only for UPI).</summary>
    [JsonProperty("start_time")]
    public string? StartTime { get; set; }

    /// <summary>End time of this authorization hold (only for UPI).</summary>
    [JsonProperty("end_time")]
    public string? EndTime { get; set; }

    /// <summary>Approve by time as passed in the authorization request (only for UPI).</summary>
    [JsonProperty("approve_by")]
    public string? ApproveBy { get; set; }

    /// <summary>CAPTURE or VOID reference number based on action.</summary>
    [JsonProperty("action_reference")]
    public string? ActionReference { get; set; }

    /// <summary>Time of action (CAPTURE or VOID).</summary>
    [JsonProperty("action_time")]
    public string? ActionTime { get; set; }
}
