namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>The channel used for the payment method. - link: Redirect-based flow where the customer is taken to an external page. - post: Native OTP flow where the merchant renders a custom UI to collect OTP. - collect: UPI collect request sent to the customer's VPA. - qrcode: UPI QR code for the customer to scan. - podQrCode: Pay on delivery QR code.</summary>
public static class PayOrderEntityChannel
{
    public const string Link = "link";

    public const string Post = "post";

    public const string Collect = "collect";

    public const string Qrcode = "qrcode";

    public const string PodQrCode = "podQrCode";
}
