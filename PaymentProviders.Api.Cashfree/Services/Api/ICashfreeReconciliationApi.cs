using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cashfree.Models;
using Refit;

namespace PaymentProviders.Api.Cashfree.Services.Api;

internal interface ICashfreeReconciliationApi
{
    [Post("/recon")]
    Task<ApiResponse<ReconEntity>> Fetch([Body] FetchReconRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
