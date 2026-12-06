using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Payment link Notify Object for SMS and Email.</summary>
public class LinkNotifyEntity
{
    /// <summary>If "true", Cashfree will send sms on customer_phone.</summary>
    [JsonProperty("send_sms")]
    public bool? SendSms { get; set; }

    /// <summary>If "true", Cashfree will send email on customer_email.</summary>
    [JsonProperty("send_email")]
    public bool? SendEmail { get; set; }
}
