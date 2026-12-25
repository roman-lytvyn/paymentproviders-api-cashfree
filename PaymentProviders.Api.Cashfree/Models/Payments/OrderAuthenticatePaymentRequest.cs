using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>To use this API, Native OTP needs to be enabled for your account.</summary>
public class OrderAuthenticatePaymentRequest
{
    /// <summary>OTP collected from the customer. Mandatory only when action is SUBMIT_OTP.</summary>
    [JsonProperty("otp")]
    public string? Otp { get; set; }

    /// <summary>Action intended for this request - can be SUBMIT_OTP or RESEND_OTP.</summary>
    /// <seealso cref="OrderAuthenticatePaymentRequestAction"/>
    [JsonProperty("action")]
    public string? Action { get; set; }
}
