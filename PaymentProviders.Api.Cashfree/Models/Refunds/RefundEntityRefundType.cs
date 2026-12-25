namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>This can be one of ["PAYMENT_AUTO_REFUND", "MERCHANT_INITIATED", "UNRECONCILED_AUTO_REFUND"].</summary>
public static class RefundEntityRefundType
{
    public const string PaymentAutoRefund = "PAYMENT_AUTO_REFUND";

    public const string MerchantInitiated = "MERCHANT_INITIATED";

    public const string UnreconciledAutoRefund = "UNRECONCILED_AUTO_REFUND";
}
