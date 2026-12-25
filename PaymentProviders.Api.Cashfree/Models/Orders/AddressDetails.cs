using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Address associated with the customer.</summary>
public class AddressDetails
{
    /// <summary>Full Name of the customer associated with the address.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>First line of the address.</summary>
    [JsonProperty("address_line_one")]
    public string? AddressLineOne { get; set; }

    /// <summary>Second line of the address.</summary>
    [JsonProperty("address_line_two")]
    public string? AddressLineTwo { get; set; }

    /// <summary>Country Name.</summary>
    [JsonProperty("country")]
    public string? Country { get; set; }

    /// <summary>Country Code.</summary>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>State Name.</summary>
    [JsonProperty("state")]
    public string? State { get; set; }

    /// <summary>State Code.</summary>
    [JsonProperty("state_code")]
    public string? StateCode { get; set; }

    /// <summary>City Name.</summary>
    [JsonProperty("city")]
    public string? City { get; set; }

    /// <summary>Pin Code/Zip Code.</summary>
    [JsonProperty("pin_code")]
    public string? PinCode { get; set; }

    /// <summary>Customer Phone Number.</summary>
    [JsonProperty("phone")]
    public string? Phone { get; set; }

    /// <summary>Cutomer Email Address.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }
}
