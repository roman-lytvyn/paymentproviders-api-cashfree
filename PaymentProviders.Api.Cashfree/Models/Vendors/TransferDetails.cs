using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class TransferDetails
{
    [JsonProperty("vendor_id")]
    public string? VendorId { get; set; }

    [JsonProperty("transfer_from")]
    public string? TransferFrom { get; set; }

    [JsonProperty("transfer_type")]
    public string? TransferType { get; set; }

    [JsonProperty("transfer_amount")]
    public decimal? TransferAmount { get; set; }

    [JsonProperty("remark")]
    public string? Remark { get; set; }

    [JsonProperty("tags")]
    public List<TransferDetailsTagsInner>? Tags { get; set; }
}
