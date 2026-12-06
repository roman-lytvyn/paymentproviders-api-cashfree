using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class VendorEntityRelatedDocsInner
{
    [JsonProperty("vendor_id")]
    public string? VendorId { get; set; }

    [JsonProperty("doc_type")]
    public string? DocType { get; set; }

    [JsonProperty("doc_value")]
    public string? DocValue { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("remarks")]
    public string? Remarks { get; set; }
}
