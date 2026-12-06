using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cashfree.Models;
using Refit;

namespace PaymentProviders.Api.Cashfree.Services.Api;

internal interface ICashfreeUtilitiesApi
{
    [Post("/utilities/pars")]
    Task<ApiResponse<PGCreatePAR200Response>> CreatePar([Body] PARRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/utilities/cardbin")]
    Task<ApiResponse<GetCardBinResponseSchema>> GetCardBin([Body] GetCardBinRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
