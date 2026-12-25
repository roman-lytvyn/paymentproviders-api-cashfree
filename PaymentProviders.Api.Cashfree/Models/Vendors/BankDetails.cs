using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class BankDetails
{
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    [JsonProperty("account_holder")]
    public string? AccountHolder { get; set; }

    [JsonProperty("ifsc")]
    public string? Ifsc { get; set; }
}
