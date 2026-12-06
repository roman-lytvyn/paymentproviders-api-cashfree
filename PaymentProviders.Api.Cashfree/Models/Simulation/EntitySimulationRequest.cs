using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Entity simulation contains payment_status and payment_error_code.</summary>
public class EntitySimulationRequest
{
    /// <summary>Payment status.</summary>
    /// <seealso cref="EntitySimulationRequestPaymentStatus"/>
    [JsonProperty("payment_status")]
    public string? PaymentStatus { get; set; }

    /// <summary>Payment error code.</summary>
    [JsonProperty("payment_error_code")]
    public string? PaymentErrorCode { get; set; }
}
