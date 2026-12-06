using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Download Vendor Document.</summary>
public class VendorDocumentDownloadResponse
{
    [JsonProperty("download_url")]
    public string? DownloadUrl { get; set; }
}
