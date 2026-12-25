using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Get Vendor Documents.</summary>
public class VendorDocumentsResponse
{
    [JsonProperty("documents")]
    public List<VendorEntityRelatedDocsInner>? Documents { get; set; }
}
