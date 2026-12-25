namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Status of the linked settlement.</summary>
public static class OrderSettlementEntitySettlementDetailsStatus
{
    public const string Success = "SUCCESS";

    public const string Pending = "PENDING";

    public const string PendingWithCashfree = "PENDING_WITH_CASHFREE";

    public const string PendingWithBank = "PENDING_WITH_BANK";

    public const string Failed = "FAILED";
}
