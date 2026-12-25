namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>One of CAPTURE or VOID.</summary>
public static class AuthorizationInPaymentsEntityAction
{
    public const string Capture = "CAPTURE";

    public const string Void = "VOID";
}
