using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Vendor Adjustment Success Response.</summary>
public class VendorAdjustmentSuccessResponse
{
    [JsonProperty("message")]
    public string? Message { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }
}
