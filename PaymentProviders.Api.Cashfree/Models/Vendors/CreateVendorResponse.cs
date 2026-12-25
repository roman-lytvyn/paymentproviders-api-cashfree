using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Create Vendor Response.</summary>
public class CreateVendorResponse
{
    [JsonProperty("email")]
    public string? Email { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("bank")]
    public BankDetails? Bank { get; set; }

    [JsonProperty("upi")]
    public string? Upi { get; set; }

    [JsonProperty("phone")]
    public decimal? Phone { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("vendor_id")]
    public string? VendorId { get; set; }

    [JsonProperty("schedule_option")]
    public ScheduleOption? ScheduleOption { get; set; }

    [JsonProperty("kyc_details")]
    public KycDetails? KycDetails { get; set; }

    [JsonProperty("dashboard_access")]
    public bool? DashboardAccess { get; set; }

    [JsonProperty("bank_details")]
    public string? BankDetails { get; set; }
}
