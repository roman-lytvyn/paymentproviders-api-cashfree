namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Specify the channel through which the payment must be processed. Can be one of ["link", "collect", "qrcode", "podQrCode"].</summary>
public static class UpiChannel
{
    public const string Link = "link";

    public const string Collect = "collect";

    public const string Qrcode = "qrcode";

    public const string PodQrCode = "podQrCode";
}
