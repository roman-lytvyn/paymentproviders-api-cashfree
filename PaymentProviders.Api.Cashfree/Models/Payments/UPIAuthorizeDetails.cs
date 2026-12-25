using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Object when you are using preauth in UPI in order pay.</summary>
public class UPIAuthorizeDetails
{
    /// <summary>Time by which this authorization should be approved by the customer.</summary>
    [JsonProperty("approve_by")]
    public string? ApproveBy { get; set; }

    /// <summary>This is the time when the UPI one time mandate will start.</summary>
    [JsonProperty("start_time")]
    public string? StartTime { get; set; }

    /// <summary>This is the time when the UPI mandate will be over. If the mandate has not been executed by this time, the funds will be returned back to the customer after this time.</summary>
    [JsonProperty("end_time")]
    public string? EndTime { get; set; }
}
