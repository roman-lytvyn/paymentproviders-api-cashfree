namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>This can be one of ["SUCCESS", "PENDING", "CANCELLED", "ONHOLD", "FAILED"].</summary>
public static class RefundEntityRefundStatus
{
    public const string Success = "SUCCESS";

    public const string Pending = "PENDING";

    public const string Cancelled = "CANCELLED";

    public const string Onhold = "ONHOLD";
}
