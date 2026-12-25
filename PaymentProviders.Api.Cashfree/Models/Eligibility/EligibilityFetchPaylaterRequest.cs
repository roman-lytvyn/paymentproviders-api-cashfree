using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Request to get eligible paylater payment methods.</summary>
public class EligibilityFetchPaylaterRequest
{
    /// <summary>cardless EMI query object.</summary>
    [JsonProperty("queries")]
    public CardlessEMIQueries? Queries { get; set; }
}
