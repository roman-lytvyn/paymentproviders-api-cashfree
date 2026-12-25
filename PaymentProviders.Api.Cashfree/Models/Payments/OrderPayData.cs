using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Cashfree.Transport;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>The data object of Order Pay API.</summary>
public class OrderPayData
{
    /// <summary>For card payments, if the response includes , redirect the customer to the page. If the response includes , display a native OTP UI to collect the OTP and submit it to .</summary>
    [JsonProperty("url")]
    public string? Url { get; set; }

    /// <summary>Key value pairs sent as the request body if the payment link requires a form submission instead of a redirect.</summary>
    [JsonProperty("payload")]
    [JsonConverter(typeof(FreeFormMapConverter))]
    public Dictionary<string, string>? Payload { get; set; }

    /// <summary>Specifies the Content-Type header that should be used when submitting the payload, for example, .</summary>
    [JsonProperty("content_type")]
    public string? ContentType { get; set; }

    /// <summary>The HTTP method to use when submitting the payload to the url. For example, POST.</summary>
    [JsonProperty("method")]
    public string? Method { get; set; }

    /// <summary>This field is available only for card payments when is returned. Display a native OTP UI and also provide an option for the customer to redirect to bank page. When the customer selects this option, redirect them to the URL.</summary>
    [JsonProperty("redirect_to_bank")]
    public string? RedirectToBank { get; set; }
}
