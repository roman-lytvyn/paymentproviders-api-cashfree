using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cashfree.Models;
using Refit;

namespace PaymentProviders.Api.Cashfree.Services.Api;

internal interface ICashfreeCustomersApi
{
    [Post("/customers")]
    Task<ApiResponse<CustomerEntity>> Create([Body] CreateCustomerRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
