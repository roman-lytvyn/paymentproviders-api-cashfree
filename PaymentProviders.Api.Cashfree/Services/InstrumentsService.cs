using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cashfree.Models;
using PaymentProviders.Api.Cashfree.Transport;

namespace PaymentProviders.Api.Cashfree.Services;

public sealed partial class InstrumentsService
{
    private readonly CashfreeTransport _transport;

    internal InstrumentsService(CashfreeTransport transport) => _transport = transport;

    /// <summary>Fetch Specific Saved Card Instrument. Use this API to fetch a specific saved card stored for the customer in Cashfree’s Token Vault.</summary>
    public Task<CashfreeResponse<InstrumentEntity>> GetAsync(string customerId, string instrumentId, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InstrumentsApi.Get(customerId, instrumentId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Delete Saved Card Instrument. Use this API to delete a specific saved card stored for the customer in Cashfree’s Token Vault.</summary>
    public Task<CashfreeResponse<DeletedInstrumentEntity>> DeleteAsync(string customerId, string instrumentId, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InstrumentsApi.Delete(customerId, instrumentId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Fetch All Saved Card Instrument. Use this API to fetch all saved cards stored for the customer in Cashfree’s Token Vault.</summary>
    public Task<CashfreeResponse<List<InstrumentEntityForAllSavedCard>>> ListAsync(string customerId, string instrumentType, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InstrumentsApi.List(customerId, CashfreeQuery.From(null).Add("instrument_type", instrumentType).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Fetch Cryptogram for a Saved Card Instrument. Use this API to retrieve the token and cryptogram for a specific saved card stored in Cashfree's Token Vault.</summary>
    public Task<CashfreeResponse<CryptogramEntity>> GetCryptogramAsync(string customerId, string instrumentId, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InstrumentsApi.GetCryptogram(customerId, instrumentId, _transport.Headers(requestOptions), cancellationToken));
}
