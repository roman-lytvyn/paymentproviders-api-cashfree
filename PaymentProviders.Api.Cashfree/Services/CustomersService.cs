using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cashfree.Models;
using PaymentProviders.Api.Cashfree.Transport;

namespace PaymentProviders.Api.Cashfree.Services;

public sealed partial class CustomersService
{
    private readonly CashfreeTransport _transport;

    internal CustomersService(CashfreeTransport transport) => _transport = transport;

    /// <summary>Create Customer at Cashfree. Use this API to register a customer in Cashfree's system before initiating payments, subscriptions, tokenisation, or other customer-linked actions. It creates a reusable *customer profile* and returns a unique identifier for future transactions.</summary>
    public Task<CashfreeResponse<CustomerEntity>> CreateAsync(CreateCustomerRequest request, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.Create(request, _transport.Headers(requestOptions), cancellationToken));
}
