namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>The simulation status. Possible values are SUCCESS, FAILED or PENDING.</summary>
public static class SimulateSettlementRequestStatus
{
    public const string Success = "SUCCESS";

    public const string Failed = "FAILED";

    public const string Pending = "PENDING";
}
