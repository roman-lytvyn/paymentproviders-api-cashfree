using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>The customer details that are necessary. Note that you can pass dummy details if your use case does not require the customer details.</summary>
public class CustomerDetails
{
    /// <summary>A unique identifier for the customer. Use alphanumeric values only.</summary>
    [JsonProperty("customer_id")]
    public string? CustomerId { get; set; }

    /// <summary>Customer email address.</summary>
    [JsonProperty("customer_email")]
    public string? CustomerEmail { get; set; }

    /// <summary>Customer phone number. To accommodate international phone numbers, ensure the number is prefixed with a '+' to override the 10-digit limitation.</summary>
    [JsonProperty("customer_phone")]
    public string? CustomerPhone { get; set; }

    /// <summary>Name of the customer.</summary>
    [JsonProperty("customer_name")]
    public string? CustomerName { get; set; }

    /// <summary>Customer's bank account number. This field is required only if you want to perform a bank account check (TPV).</summary>
    [JsonProperty("customer_bank_account_number")]
    public string? CustomerBankAccountNumber { get; set; }

    /// <summary>Customer's bank IFSC. Required if you want to do a bank account check (TPV).</summary>
    [JsonProperty("customer_bank_ifsc")]
    public string? CustomerBankIfsc { get; set; }

    /// <summary>Customer's bank code. Required for net banking payments, if you want to do a bank account check (TPV).</summary>
    [JsonProperty("customer_bank_code")]
    public decimal? CustomerBankCode { get; set; }

    /// <summary>Customer's identifier at Cashfree. You will get this when you create/get customer.</summary>
    [JsonProperty("customer_uid")]
    public string? CustomerUid { get; set; }
}
