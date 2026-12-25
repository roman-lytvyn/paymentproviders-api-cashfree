using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Success response for submitting or resending OTP.</summary>
public class OrderAuthenticateEntity
{
    /// <summary>Cashfree payment ID for which this request was sent.</summary>
    [JsonProperty("cf_payment_id")]
    public string? CfPaymentId { get; set; }

    /// <summary>The action that was requested.</summary>
    /// <seealso cref="OrderAuthenticateEntityAction"/>
    [JsonProperty("action")]
    public string? Action { get; set; }

    /// <summary>Status of this action - will be either success or failed. If the action is success, you should still call payment status API to verify the final payment status.</summary>
    /// <seealso cref="OrderAuthenticateEntityAuthenticateStatus"/>
    [JsonProperty("authenticate_status")]
    public string? AuthenticateStatus { get; set; }

    /// <summary>Human readable message which describes the status in more detail.</summary>
    [JsonProperty("payment_message")]
    public string? PaymentMessage { get; set; }
}
