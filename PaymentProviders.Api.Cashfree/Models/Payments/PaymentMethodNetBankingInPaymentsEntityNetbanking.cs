using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class PaymentMethodNetBankingInPaymentsEntityNetbanking
{
    [JsonProperty("channel")]
    public string? Channel { get; set; }

    [JsonProperty("netbanking_bank_code")]
    public long? NetbankingBankCode { get; set; }

    [JsonProperty("netbanking_bank_name")]
    public string? NetbankingBankName { get; set; }

    [JsonProperty("netbanking_ifsc")]
    public string? NetbankingIfsc { get; set; }

    [JsonProperty("netbanking_account_number")]
    public string? NetbankingAccountNumber { get; set; }
}
