using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Cashfree.Transport;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Adjust Vendor Balance Request.</summary>
public class AdjustVendorBalanceRequest
{
    /// <summary>Mention to whom you want to transfer the on demand balance. Possible values - MERCHANT, VENDOR.</summary>
    [JsonProperty("transfer_from")]
    public string? TransferFrom { get; set; }

    /// <summary>Mention the type of transfer. Possible values: ON_DEMAND.</summary>
    [JsonProperty("transfer_type")]
    public string? TransferType { get; set; }

    /// <summary>Mention the on demand transfer amount.</summary>
    [JsonProperty("transfer_amount")]
    public decimal? TransferAmount { get; set; }

    /// <summary>Mention remarks if any for the on demand transfer.</summary>
    [JsonProperty("remark")]
    public string? Remark { get; set; }

    /// <summary>Provide additional data fields using tags.</summary>
    [JsonProperty("tags")]
    [JsonConverter(typeof(FreeFormMapConverter))]
    public Dictionary<string, string>? Tags { get; set; }
}
