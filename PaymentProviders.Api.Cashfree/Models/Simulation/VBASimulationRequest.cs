using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>VBA simulation contains VBA and remitter information for simulation.</summary>
public class VBASimulationRequest
{
    /// <summary>IFSC of the issues VBA.</summary>
    [JsonProperty("vba_ifsc")]
    public string? VbaIfsc { get; set; }

    /// <summary>UTR of the transaction.</summary>
    [JsonProperty("utr")]
    public string? Utr { get; set; }

    /// <summary>Amount of the transaction.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>Account from which transaction was done.</summary>
    [JsonProperty("remitter_account")]
    public string? RemitterAccount { get; set; }

    /// <summary>IFSC of the remitter.</summary>
    [JsonProperty("remitter_ifsc")]
    public string? RemitterIfsc { get; set; }

    /// <summary>Name of the remitter.</summary>
    [JsonProperty("remitter_name")]
    public string? RemitterName { get; set; }

    /// <summary>Phone number of the remitter.</summary>
    [JsonProperty("phone")]
    public string? Phone { get; set; }
}
