using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class PaymentMethodCardEMIInPaymentsEntityEmi
{
    [JsonProperty("channel")]
    public string? Channel { get; set; }

    [JsonProperty("card_number")]
    public string? CardNumber { get; set; }

    [JsonProperty("card_network")]
    public string? CardNetwork { get; set; }

    [JsonProperty("card_type")]
    public string? CardType { get; set; }

    [JsonProperty("card_country")]
    public string? CardCountry { get; set; }

    [JsonProperty("card_bank_name")]
    public string? CardBankName { get; set; }

    [JsonProperty("card_network_reference_id")]
    public string? CardNetworkReferenceId { get; set; }

    [JsonProperty("emi_tenure")]
    public decimal? EmiTenure { get; set; }

    [JsonProperty("emi_details")]
    public PaymentMethodCardEMIInPaymentsEntityEmiEmiDetails? EmiDetails { get; set; }
}
