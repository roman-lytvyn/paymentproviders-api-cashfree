using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Filters for this order. Card bins, card schemes, card issuing bank and card suffixes.</summary>
public class OrderPaymentMethodFilters
{
    /// <summary>Allowed card EMI tenure for the order.</summary>
    [JsonProperty("card_emi_tenure")]
    public long? CardEmiTenure { get; set; }

    /// <summary>Allowed card EMI bins for the order.</summary>
    [JsonProperty("card_emi_bins")]
    public List<long>? CardEmiBins { get; set; }

    /// <summary>Allowed card EMI schemes for the order.</summary>
    [JsonProperty("card_emi_schemes")]
    public List<string>? CardEmiSchemes { get; set; }

    /// <summary>Allowed card EMI suffixes for the order.</summary>
    [JsonProperty("card_emi_suffix")]
    public List<long>? CardEmiSuffix { get; set; }

    /// <summary>Allowed card EMI issuing bank for the order.</summary>
    [JsonProperty("card_emi_issuing_bank")]
    public List<string>? CardEmiIssuingBank { get; set; }

    /// <summary>Allowed card bins for the order.</summary>
    [JsonProperty("card_bins")]
    public List<long>? CardBins { get; set; }

    /// <summary>Allowed card schemes for the order.</summary>
    [JsonProperty("card_schemes")]
    public List<string>? CardSchemes { get; set; }

    /// <summary>Allowed card suffixes for the order.</summary>
    [JsonProperty("card_suffix")]
    public List<long>? CardSuffix { get; set; }

    /// <summary>Allowed card issuing bank for the order.</summary>
    [JsonProperty("card_issuing_bank")]
    public List<string>? CardIssuingBank { get; set; }
}
