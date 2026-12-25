using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cashfree.Models;
using Refit;

namespace PaymentProviders.Api.Cashfree.Services.Api;

internal interface ICashfreeInstrumentsApi
{
    [Get("/customers/{customerId}/instruments/{instrumentId}")]
    Task<ApiResponse<InstrumentEntity>> Get(string customerId, string instrumentId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/customers/{customerId}/instruments/{instrumentId}")]
    Task<ApiResponse<DeletedInstrumentEntity>> Delete(string customerId, string instrumentId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/customers/{customerId}/instruments")]
    Task<ApiResponse<List<InstrumentEntityForAllSavedCard>>> List(string customerId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/customers/{customerId}/instruments/{instrumentId}/cryptogram")]
    Task<ApiResponse<CryptogramEntity>> GetCryptogram(string customerId, string instrumentId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
