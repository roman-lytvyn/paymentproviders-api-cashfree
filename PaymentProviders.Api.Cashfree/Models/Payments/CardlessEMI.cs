using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Request body for cardless EMI payment method.</summary>
public class CardlessEMI
{
    /// <summary>The channel for cardless EMI is always <c>link</c>.</summary>
    [JsonProperty("channel")]
    public string? Channel { get; set; }

    /// <summary>One of [<c>flexmoney</c>, <c>zestmoney</c>, <c>hdfc</c>, <c>icici</c>, <c>cashe</c>, <c>idfc</c>, <c>kotak</c>, <c>snapmint</c>, <c>bharatx</c>].</summary>
    /// <seealso cref="CardlessEMIProvider"/>
    [JsonProperty("provider")]
    public string? Provider { get; set; }

    /// <summary>Customers phone number for this payment instrument. If the customer is not eligible you will receive a 400 error with type as 'invalid_request_error' and code as 'invalid_request_error'.</summary>
    [JsonProperty("phone")]
    public string? Phone { get; set; }

    /// <summary>EMI tenure for the selected provider. This is mandatory when provider is one of [<c>hdfc</c>, <c>icici</c>, <c>cashe</c>, <c>idfc</c>, <c>kotak</c>].</summary>
    [JsonProperty("emi_tenure")]
    public long? EmiTenure { get; set; }
}
