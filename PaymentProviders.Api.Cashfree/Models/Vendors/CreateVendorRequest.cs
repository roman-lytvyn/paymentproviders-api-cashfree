using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Create Vendor Request.</summary>
public class CreateVendorRequest
{
    /// <summary>Specify the unique Vendor ID to identify the beneficiary. Alphanumeric and underscore (_) allowed.</summary>
    [JsonProperty("vendor_id")]
    public string? VendorId { get; set; }

    /// <summary>Specify the status of vendor that should be updated. Possible values: ACTIVE,BLOCKED, DELETED.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Specify the name of the vendor to be updated. Name should not have any special character except . / - &amp;.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Specify the vendor email ID that should be updated. String in email ID format (Ex:johndoe_1@cashfree.com) should contain @ and dot (.).</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>Specify the beneficiaries phone number to be updated. Phone number registered in India (only digits, 8 - 12 characters after excluding +91).</summary>
    [JsonProperty("phone")]
    public string? Phone { get; set; }

    /// <summary>Specify if the vendor bank account details should be verified. Possible values: true or false.</summary>
    [JsonProperty("verify_account")]
    public bool? VerifyAccount { get; set; }

    /// <summary>Update if the vendor will have dashboard access or not. Possible values are: true or false.</summary>
    [JsonProperty("dashboard_access")]
    public bool? DashboardAccess { get; set; }

    /// <summary>Specify the settlement cycle to be updated. View the settlement cycle details from the "Settlement Cycles Supported" table. If no schedule option is configured, the settlement cycle ID "1" will be in effect. Select "8" or "9" if you want to schedule instant vendor settlements.</summary>
    [JsonProperty("schedule_option")]
    public decimal? ScheduleOption { get; set; }

    [JsonProperty("bank")]
    public BankDetails? Bank { get; set; }

    [JsonProperty("upi")]
    public UpiDetails? Upi { get; set; }

    [JsonProperty("kyc_details")]
    public KycDetails? KycDetails { get; set; }
}
