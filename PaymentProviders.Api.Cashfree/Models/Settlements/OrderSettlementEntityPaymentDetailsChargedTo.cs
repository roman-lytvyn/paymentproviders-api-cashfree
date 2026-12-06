namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Indicates who bears Cashfree's service charges.</summary>
public static class OrderSettlementEntityPaymentDetailsChargedTo
{
    public const string Merchant = "MERCHANT";

    public const string Customer = "CUSTOMER";

    public const string MerchantAndCustomer = "MERCHANT_AND_CUSTOMER";

    public const string Vendor = "VENDOR";
}
