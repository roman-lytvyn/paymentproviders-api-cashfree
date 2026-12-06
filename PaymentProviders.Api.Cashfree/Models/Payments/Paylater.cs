using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Paylater payment method.</summary>
public class Paylater
{
    /// <summary>The channel for cardless EMI is always <c>link</c>.</summary>
    [JsonProperty("channel")]
    public string? Channel { get; set; }

    /// <summary>One of ["kotak", "flexipay", "zestmoney", "lazypay", "olapostpaid","simpl", "freechargepaylater"]. Please note that Flexipay is offered by HDFC bank.</summary>
    /// <seealso cref="PaylaterProvider"/>
    [JsonProperty("provider")]
    public string? Provider { get; set; }

    /// <summary>Customers phone number for this payment instrument. If the customer is not eligible you will receive a 400 error with type as 'invalid_request_error' and code as 'invalid_request_error'.</summary>
    [JsonProperty("phone")]
    public string? Phone { get; set; }
}
