using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class BalanceDetails
{
    [JsonProperty("merchant_id")]
    public decimal? MerchantId { get; set; }

    [JsonProperty("vendor_id")]
    public string? VendorId { get; set; }

    [JsonProperty("merchant_unsettled")]
    public decimal? MerchantUnsettled { get; set; }

    [JsonProperty("vendor_unsettled")]
    public decimal? VendorUnsettled { get; set; }
}
