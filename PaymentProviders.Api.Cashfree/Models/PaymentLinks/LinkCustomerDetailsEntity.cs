using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Payment link customer entity.</summary>
public class LinkCustomerDetailsEntity
{
    /// <summary>Customer phone number.</summary>
    [JsonProperty("customer_phone")]
    public string? CustomerPhone { get; set; }

    /// <summary>Customer email address.</summary>
    [JsonProperty("customer_email")]
    public string? CustomerEmail { get; set; }

    /// <summary>Customer name.</summary>
    [JsonProperty("customer_name")]
    public string? CustomerName { get; set; }

    /// <summary>Customer Bank Account Number.</summary>
    [JsonProperty("customer_bank_account_number")]
    public string? CustomerBankAccountNumber { get; set; }

    /// <summary>Customer Bank Ifsc.</summary>
    [JsonProperty("customer_bank_ifsc")]
    public string? CustomerBankIfsc { get; set; }

    /// <summary>Customer Bank Code.</summary>
    [JsonProperty("customer_bank_code")]
    public long? CustomerBankCode { get; set; }

    /// <summary>Customer Bank Account Holder Name.</summary>
    [JsonProperty("customer_bank_acoount_holder_name")]
    public string? CustomerBankAcoountHolderName { get; set; }
}
