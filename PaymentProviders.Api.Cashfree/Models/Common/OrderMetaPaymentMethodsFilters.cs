using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Allowed payment modes for this order. Along with multiple filters for cards can be added to this key. And this filtering will be honoured during transaction creation.</summary>
public class OrderMetaPaymentMethodsFilters
{
    /// <summary>Allowed payment modes for this order. credit_card, debit_card, netbanking, paylater, etc are the values that can be passed to this parameter.</summary>
    [JsonProperty("methods")]
    public OrderMetaPaymentMethodsFiltersMethods? Methods { get; set; }

    /// <summary>Filters for this order. Card bins, card schemes, card issuing bank and card suffixes.</summary>
    [JsonProperty("filters")]
    public OrderPaymentMethodFilters? Filters { get; set; }
}
