namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>One of ALT_ID, TOKEN, APPLE_PAY, Indicator for authentication mode.</summary>
public static class PayOrderAuthorizeOnlyRequestAuthorizationDataTransactionType
{
    public const string AltId = "ALT_ID";

    public const string Token = "TOKEN";

    public const string ApplePay = "APPLE_PAY";
}
