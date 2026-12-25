using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>eligibilty request for cardless.</summary>
public class EligibilityFetchCardlessEMIRequest
{
    /// <summary>cardless EMI query object.</summary>
    [JsonProperty("queries")]
    public CardlessEMIQueries? Queries { get; set; }
}
