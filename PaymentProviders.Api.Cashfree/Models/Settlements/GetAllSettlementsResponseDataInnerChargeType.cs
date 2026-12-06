namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Indicates how Cashfree's service charges are applied for this settlement.</summary>
public static class GetAllSettlementsResponseDataInnerChargeType
{
    public const string Prepaid = "PREPAID";

    public const string Postpaid = "POSTPAID";

    public const string Surcharge = "SURCHARGE";

    public const string PrepaidSurcharge = "PREPAID_SURCHARGE";

    public const string PostpaidSurcharge = "POSTPAID_SURCHARGE";
}
