namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>The channel for card payments can be "link" or "post". Use "post" to request Native OTP authentication, where the merchant must render the Native OTP UI to collect the OTP. Otherwise, use link for the redirection flow.</summary>
public static class CardChannel
{
    public const string Link = "link";

    public const string Post = "post";
}
