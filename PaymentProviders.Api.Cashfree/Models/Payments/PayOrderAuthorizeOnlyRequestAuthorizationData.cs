using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Details required for authorization, received in authentication response from processor.</summary>
public class PayOrderAuthorizeOnlyRequestAuthorizationData
{
    [JsonProperty("authentication_token")]
    public string? AuthenticationToken { get; set; }

    [JsonProperty("directory_server_transaction_id")]
    public string? DirectoryServerTransactionId { get; set; }

    [JsonProperty("three_ds_server_transaction_id")]
    public string? ThreeDsServerTransactionId { get; set; }

    [JsonProperty("eci")]
    public string? Eci { get; set; }

    [JsonProperty("token_number")]
    public string? TokenNumber { get; set; }

    [JsonProperty("token_expiry_year")]
    public string? TokenExpiryYear { get; set; }

    [JsonProperty("token_expiry_month")]
    public string? TokenExpiryMonth { get; set; }

    [JsonProperty("token_cryptogram")]
    public string? TokenCryptogram { get; set; }

    /// <summary>One of ALT_ID, TOKEN, APPLE_PAY, Indicator for authentication mode.</summary>
    /// <seealso cref="PayOrderAuthorizeOnlyRequestAuthorizationDataTransactionType"/>
    [JsonProperty("transaction_type")]
    public string? TransactionType { get; set; }
}
