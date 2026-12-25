namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Action intended for this request - can be SUBMIT_OTP or RESEND_OTP.</summary>
public static class OrderAuthenticatePaymentRequestAction
{
    public const string SubmitOtp = "SUBMIT_OTP";

    public const string ResendOtp = "RESEND_OTP";
}
