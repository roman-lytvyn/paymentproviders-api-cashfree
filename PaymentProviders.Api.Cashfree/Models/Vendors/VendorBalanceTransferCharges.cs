using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Vendor Balance Transfer Charges entity object.</summary>
public class VendorBalanceTransferCharges
{
    [JsonProperty("service_charges")]
    public decimal? ServiceCharges { get; set; }

    [JsonProperty("service_tax")]
    public decimal? ServiceTax { get; set; }

    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    [JsonProperty("billed_to")]
    public string? BilledTo { get; set; }

    [JsonProperty("is_postpaid")]
    public bool? IsPostpaid { get; set; }
}
