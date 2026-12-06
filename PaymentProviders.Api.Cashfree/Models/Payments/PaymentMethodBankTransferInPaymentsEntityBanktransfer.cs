using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class PaymentMethodBankTransferInPaymentsEntityBanktransfer
{
    [JsonProperty("channel")]
    public string? Channel { get; set; }

    [JsonProperty("banktransfer_bank_name")]
    public string? BanktransferBankName { get; set; }

    [JsonProperty("banktransfer_ifsc")]
    public string? BanktransferIfsc { get; set; }

    [JsonProperty("banktransfer_account_number")]
    public string? BanktransferAccountNumber { get; set; }
}
