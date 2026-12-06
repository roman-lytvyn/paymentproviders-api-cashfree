using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class KycDetails
{
    [JsonProperty("account_type")]
    public string? AccountType { get; set; }

    [JsonProperty("business_type")]
    public string? BusinessType { get; set; }

    [JsonProperty("uidai")]
    public decimal? Uidai { get; set; }

    [JsonProperty("gst")]
    public string? Gst { get; set; }

    [JsonProperty("cin")]
    public string? Cin { get; set; }

    [JsonProperty("pan")]
    public string? Pan { get; set; }

    [JsonProperty("passport_number")]
    public string? PassportNumber { get; set; }

    [JsonProperty("driving_license")]
    public string? DrivingLicense { get; set; }

    [JsonProperty("voter_id")]
    public string? VoterId { get; set; }
}
