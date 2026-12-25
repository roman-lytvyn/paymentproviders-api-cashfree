using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Address given for cart details.</summary>
public class CartAddress
{
    [JsonProperty("full_name")]
    public string? FullName { get; set; }

    [JsonProperty("country")]
    public string? Country { get; set; }

    [JsonProperty("city")]
    public string? City { get; set; }

    [JsonProperty("state")]
    public string? State { get; set; }

    [JsonProperty("pincode")]
    public string? Pincode { get; set; }

    [JsonProperty("address_1")]
    public string? Address1 { get; set; }

    [JsonProperty("address_2")]
    public string? Address2 { get; set; }
}
