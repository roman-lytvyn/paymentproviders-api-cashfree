using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Single EMI object.</summary>
public class EMIPlansArray
{
    [JsonProperty("tenure")]
    public long? Tenure { get; set; }

    [JsonProperty("interest_rate")]
    public decimal? InterestRate { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("emi")]
    public long? Emi { get; set; }

    [JsonProperty("total_interest")]
    public long? TotalInterest { get; set; }

    [JsonProperty("total_amount")]
    public long? TotalAmount { get; set; }
}
