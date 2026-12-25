using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Payment link meta information object.</summary>
public class LinkMetaResponseEntity
{
    /// <summary>Notification URL for server-server communication. It should be an https URL.</summary>
    [JsonProperty("notify_url")]
    public string? NotifyUrl { get; set; }

    /// <summary>If "true", link will directly open UPI Intent flow on mobile, and normal link flow elsewhere.</summary>
    [JsonProperty("upi_intent")]
    public string? UpiIntent { get; set; }

    /// <summary>The URL to which user will be redirected to after the payment is done on the link. Maximum length: 250.</summary>
    [JsonProperty("return_url")]
    public string? ReturnUrl { get; set; }

    /// <summary>Allowed payment modes for this link. Pass comma-separated values among following options - "cc", "dc", "ccc", "ppc", "nb", "upi", "paypal", "app". Leave it blank to show all available payment methods.</summary>
    [JsonProperty("payment_methods")]
    public string? PaymentMethods { get; set; }
}
