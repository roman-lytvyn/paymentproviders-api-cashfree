using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cashfree.Models;
using PaymentProviders.Api.Cashfree.Transport;

namespace PaymentProviders.Api.Cashfree.Services;

public sealed partial class UtilitiesService
{
    private readonly CashfreeTransport _transport;

    internal UtilitiesService(CashfreeTransport transport) => _transport = transport;

    /// <summary>Get PAR. Use this API to get Payment Account Reference (PAR) by providing plain card details.</summary>
    public Task<CashfreeResponse<PGCreatePAR200Response>> CreateParAsync(PARRequest request, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.UtilitiesApi.CreatePar(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get Card BIN Details. Use this API to get Card BIN (Bank Identification Number) details.</summary>
    public Task<CashfreeResponse<GetCardBinResponseSchema>> GetCardBinAsync(GetCardBinRequest request, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.UtilitiesApi.GetCardBin(request, _transport.Headers(requestOptions), cancellationToken));
}
