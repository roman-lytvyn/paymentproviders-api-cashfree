using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>The customer details that are necessary. Note that you can pass dummy details if your use case does not require the customer details.</summary>
public class CustomerDetailsResponse
{
    /// <summary>A unique identifier for the customer. Use alphanumeric values only.</summary>
    [JsonProperty("customer_id")]
    public string? CustomerId { get; set; }

    /// <summary>Customer email address.</summary>
    [JsonProperty("customer_email")]
    public string? CustomerEmail { get; set; }

    /// <summary>Customer phone number.</summary>
    [JsonProperty("customer_phone")]
    public string? CustomerPhone { get; set; }

    /// <summary>Name of the customer.</summary>
    [JsonProperty("customer_name")]
    public string? CustomerName { get; set; }

    /// <summary>Customer bank account. Required if you want to do a bank account check (TPV).</summary>
    [JsonProperty("customer_bank_account_number")]
    public string? CustomerBankAccountNumber { get; set; }

    /// <summary>Customer bank IFSC. Required if you want to do a bank account check (TPV).</summary>
    [JsonProperty("customer_bank_ifsc")]
    public string? CustomerBankIfsc { get; set; }

    /// <summary>Customer bank code. Required for net banking payments, if you want to do a bank account check (TPV).</summary>
    [JsonProperty("customer_bank_code")]
    public decimal? CustomerBankCode { get; set; }

    /// <summary>Customer identifier at Cashfree. You will get this when you create/get customer.</summary>
    [JsonProperty("customer_uid")]
    public string? CustomerUid { get; set; }
}
