using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>UPI collect payment method object.</summary>
public class Upi
{
    /// <summary>Specify the channel through which the payment must be processed. Can be one of ["link", "collect", "qrcode", "podQrCode"].</summary>
    /// <seealso cref="UpiChannel"/>
    [JsonProperty("channel")]
    public string? Channel { get; set; }

    /// <summary>Customer UPI VPA to process payment. ### Important This is a required parameter for channel = <c>collect</c>.</summary>
    [JsonProperty("upi_id")]
    public string? UpiId { get; set; }

    /// <summary>use this if you want cashfree to show a loader. Sample response below. It is only supported for collect <c>action:collect</c> will be returned with <c>data.url</c> having the link for redirection.</summary>
    [JsonProperty("upi_redirect_url")]
    public bool? UpiRedirectUrl { get; set; }

    /// <summary>The UPI request will be valid for this expiry minutes. This parameter is only applicable for a UPI collect payment. The default value is 5 minutes. You should keep the minimum as 5 minutes, and maximum as 15 minutes.</summary>
    [JsonProperty("upi_expiry_minutes")]
    public decimal? UpiExpiryMinutes { get; set; }

    /// <summary>For one time mandate on UPI. Set this as authorize_only = true. Please note that you can only use the "collect" channel if you are sending a one time mandate request.</summary>
    [JsonProperty("authorize_only")]
    public bool? AuthorizeOnly { get; set; }

    /// <summary>Object when you are using preauth in UPI in order pay.</summary>
    [JsonProperty("authorization")]
    public UPIAuthorizeDetails? Authorization { get; set; }
}
