namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Status of this action - will be either success or failed. If the action is success, you should still call payment status API to verify the final payment status.</summary>
public static class OrderAuthenticateEntityAuthenticateStatus
{
    public const string Failed = "FAILED";

    public const string Success = "SUCCESS";
}
