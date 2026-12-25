using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>The error details are present only for failed payments.</summary>
public class ErrorDetailsInPaymentsEntity
{
    [JsonProperty("error_code")]
    public string? ErrorCode { get; set; }

    [JsonProperty("error_description")]
    public string? ErrorDescription { get; set; }

    [JsonProperty("error_reason")]
    public string? ErrorReason { get; set; }

    [JsonProperty("error_source")]
    public string? ErrorSource { get; set; }

    [JsonProperty("error_code_raw")]
    public string? ErrorCodeRaw { get; set; }

    [JsonProperty("error_description_raw")]
    public string? ErrorDescriptionRaw { get; set; }

    [JsonProperty("error_subcode_raw")]
    public string? ErrorSubcodeRaw { get; set; }
}
