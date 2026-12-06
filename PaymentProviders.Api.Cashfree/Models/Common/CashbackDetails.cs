using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Cashback detail boject.</summary>
public class CashbackDetails
{
    /// <summary>Type of discount.</summary>
    /// <seealso cref="CashbackDetailsCashbackType"/>
    [JsonProperty("cashback_type")]
    public string? CashbackType { get; set; }

    /// <summary>Value of Discount.</summary>
    [JsonProperty("cashback_value")]
    public decimal? CashbackValue { get; set; }

    /// <summary>Maximum Value of Cashback allowed.</summary>
    [JsonProperty("max_cashback_amount")]
    public decimal? MaxCashbackAmount { get; set; }
}
