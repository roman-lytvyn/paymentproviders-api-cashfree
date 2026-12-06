using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Update Vendor Request.</summary>
public class UpdateVendorRequest
{
    /// <summary>Specify the status of vendor that should be updated. Possible value: ACTIVE.</summary>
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

    /// <summary>Specify the vendor bank account details to be updated.</summary>
    [JsonProperty("bank")]
    public List<BankDetails>? Bank { get; set; }

    /// <summary>Updated beneficiary upi vpa. Alphanumeric, dot (.), hyphen (-), at sign (@), and underscore allowed (100 character limit). Note: underscore and dot (.) gets accepted before and after @, but hyphen (-) is only accepted before @ sign.</summary>
    [JsonProperty("upi")]
    public List<UpiDetails>? Upi { get; set; }

    /// <summary>Specify the kyc details that should be updated.</summary>
    [JsonProperty("kyc_details")]
    public List<KycDetails>? KycDetails { get; set; }
}
