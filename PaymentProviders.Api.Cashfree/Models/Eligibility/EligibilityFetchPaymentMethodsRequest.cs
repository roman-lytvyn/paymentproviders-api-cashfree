using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>eligibilty request to find eligible payment method.</summary>
public class EligibilityFetchPaymentMethodsRequest
{
    /// <summary>Payment Method Query Object.</summary>
    [JsonProperty("queries")]
    public PaymentMethodsQueries? Queries { get; set; }

    /// <summary>Filter for Payment Methods.</summary>
    [JsonProperty("filters")]
    public PaymentMethodsFilters? Filters { get; set; }
}
