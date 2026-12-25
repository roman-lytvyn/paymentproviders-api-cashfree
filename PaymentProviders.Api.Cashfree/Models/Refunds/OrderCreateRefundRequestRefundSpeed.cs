namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Speed at which the refund is processed. It's an optional field with default being STANDARD.</summary>
public static class OrderCreateRefundRequestRefundSpeed
{
    public const string Standard = "STANDARD";

    public const string Instant = "INSTANT";
}
