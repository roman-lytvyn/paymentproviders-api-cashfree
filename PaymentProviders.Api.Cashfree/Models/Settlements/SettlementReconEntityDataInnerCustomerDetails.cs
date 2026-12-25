using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class SettlementReconEntityDataInnerCustomerDetails
{
    /// <summary>Customer phone number.</summary>
    [JsonProperty("customer_phone")]
    public string? CustomerPhone { get; set; }

    /// <summary>Customer email.</summary>
    [JsonProperty("customer_email")]
    public string? CustomerEmail { get; set; }

    /// <summary>Customer name.</summary>
    [JsonProperty("customer_name")]
    public string? CustomerName { get; set; }

    /// <summary>Customer's id.</summary>
    [JsonProperty("customer_id")]
    public string? CustomerId { get; set; }

    /// <summary>Customer bank account number.</summary>
    [JsonProperty("customer_bank_account_number")]
    public string? CustomerBankAccountNumber { get; set; }

    /// <summary>Customer bank code.</summary>
    [JsonProperty("customer_bank_code")]
    public string? CustomerBankCode { get; set; }

    /// <summary>Customer bank IFSC.</summary>
    [JsonProperty("customer_bank_ifsc")]
    public string? CustomerBankIfsc { get; set; }
}
