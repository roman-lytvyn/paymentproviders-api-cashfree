using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Update Vendor Response.</summary>
public class UpdateVendorResponse
{
    [JsonProperty("email")]
    public string? Email { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("bank")]
    public BankDetails? Bank { get; set; }

    [JsonProperty("upi")]
    public string? Upi { get; set; }

    [JsonProperty("added_on")]
    public string? AddedOn { get; set; }

    [JsonProperty("updated_on")]
    public string? UpdatedOn { get; set; }

    [JsonProperty("vendor_type")]
    public string? VendorType { get; set; }

    [JsonProperty("account_type")]
    public string? AccountType { get; set; }

    [JsonProperty("business_type")]
    public string? BusinessType { get; set; }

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

    [JsonProperty("related_docs")]
    public List<VendorEntityRelatedDocsInner>? RelatedDocs { get; set; }
}
