using System.Collections.Generic;
using PaymentProviders.Api.Cashfree.Transport;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Optional query parameters of <c>PaymentLinks.ListOrdersAsync</c>.</summary>
public class PaymentLinksListOrdersOptions
{
    /// <summary>Mention What is status of orders you want to fetch, default is PAID. Possible value: ALL, PAID.</summary>
    public string? Status { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        CashfreeQuery.From(null)
            .Add("status", Status)
            .Values;
}
