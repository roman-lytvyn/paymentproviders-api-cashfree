using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Fetch Vendor Recon details success response.</summary>
public class VendorRecon200Response
{
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }

    [JsonProperty("data")]
    public List<VendorRecon200ResponseDataInner>? Data { get; set; }

    [JsonProperty("limit")]
    public long? Limit { get; set; }
}
