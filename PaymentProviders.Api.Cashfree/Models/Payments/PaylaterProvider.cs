namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>One of ["kotak", "flexipay", "zestmoney", "lazypay", "olapostpaid","simpl", "freechargepaylater"]. Please note that Flexipay is offered by HDFC bank.</summary>
public static class PaylaterProvider
{
    public const string Kotak = "kotak";

    public const string Flexipay = "flexipay";

    public const string Zestmoney = "zestmoney";

    public const string Lazypay = "lazypay";

    public const string Olapostpaid = "olapostpaid";

    public const string Simpl = "simpl";

    public const string Freechargepaylater = "freechargepaylater";
}
