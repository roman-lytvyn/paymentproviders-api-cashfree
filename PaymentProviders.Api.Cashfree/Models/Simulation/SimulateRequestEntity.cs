namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Entity type should be PAYMENTS, SUBS_PAYMENTS OR VBA_TRANSFER only.</summary>
public static class SimulateRequestEntity
{
    public const string Payments = "PAYMENTS";

    public const string SubsPayments = "SUBS_PAYMENTS";

    public const string VbaTransfer = "VBA_TRANSFER";
}
