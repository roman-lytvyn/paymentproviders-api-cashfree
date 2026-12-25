using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Vendor entity object.</summary>
public class VendorEntity
{
    [JsonProperty("email")]
    public string? Email { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("phone")]
    public string? Phone { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("vendor_id")]
    public string? VendorId { get; set; }

    [JsonProperty("added_on")]
    public string? AddedOn { get; set; }

    [JsonProperty("updated_on")]
    public string? UpdatedOn { get; set; }

    [JsonProperty("bank")]
    public BankDetails? Bank { get; set; }

    [JsonProperty("upi")]
    public string? Upi { get; set; }

    [JsonProperty("schedule_option")]
    public ScheduleOption? ScheduleOption { get; set; }

    [JsonProperty("vendor_type")]
    public string? VendorType { get; set; }

    [JsonProperty("account_type")]
    public string? AccountType { get; set; }

    [JsonProperty("business_type")]
    public string? BusinessType { get; set; }

    [JsonProperty("remarks")]
    public string? Remarks { get; set; }

    [JsonProperty("related_docs")]
    public List<VendorEntityRelatedDocsInner>? RelatedDocs { get; set; }
}
