namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>The transaction status can be one of ["SUCCESS", "NOT_ATTEMPTED", "FAILED", "USER_DROPPED", "VOID", "CANCELLED", "PENDING"].</summary>
public static class PaymentEntityPaymentStatus
{
    public const string Success = "SUCCESS";

    public const string NotAttempted = "NOT_ATTEMPTED";

    public const string Failed = "FAILED";

    public const string UserDropped = "USER_DROPPED";

    public const string Void = "VOID";

    public const string Cancelled = "CANCELLED";

    public const string Pending = "PENDING";
}
