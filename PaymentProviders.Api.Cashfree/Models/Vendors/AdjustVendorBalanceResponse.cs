using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Adjust Vendor Balance Response.</summary>
public class AdjustVendorBalanceResponse
{
    [JsonProperty("settlement_id")]
    public decimal? SettlementId { get; set; }

    [JsonProperty("transfer_details")]
    public TransferDetails? TransferDetails { get; set; }

    [JsonProperty("balances")]
    public BalanceDetails? Balances { get; set; }

    [JsonProperty("charges")]
    public ChargesDetails? Charges { get; set; }
}
