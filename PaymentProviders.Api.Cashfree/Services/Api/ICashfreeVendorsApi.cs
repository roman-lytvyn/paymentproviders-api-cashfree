using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cashfree.Models;
using Refit;

namespace PaymentProviders.Api.Cashfree.Services.Api;

internal interface ICashfreeVendorsApi
{
    [Post("/easy-split/vendors/{vendorId}/adjustment")]
    Task<ApiResponse<VendorAdjustmentSuccessResponse>> CreateAdjustment(string vendorId, [Body] VendorAdjustmentRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/easy-split/vendors/{vendorId}/transfer")]
    Task<ApiResponse<AdjustVendorBalanceResponse>> CreateOnDemandTransfer(string vendorId, [Body] AdjustVendorBalanceRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/easy-split/vendors")]
    Task<ApiResponse<CreateVendorResponse>> Create([Body] CreateVendorRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/easy-split/vendor-docs/{vendorId}/download/{docType}")]
    Task<ApiResponse<VendorDocumentDownloadResponse>> DownloadDocument(string vendorId, string docType, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/easy-split/vendors/{vendorId}")]
    Task<ApiResponse<VendorEntity>> Get(string vendorId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/easy-split/vendors/{vendorId}")]
    Task<ApiResponse<UpdateVendorResponse>> Update(string vendorId, [Body] UpdateVendorRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/easy-split/vendors/{vendorId}/balances")]
    Task<ApiResponse<VendorBalance>> GetBalance(string vendorId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/easy-split/amount/{amount}/charges")]
    Task<ApiResponse<VendorBalanceTransferCharges>> GetBalanceTransferCharges(string amount, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/easy-split/vendor-docs/{vendorId}")]
    Task<ApiResponse<VendorDocumentsResponse>> ListDocuments(string vendorId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/recon/vendor")]
    Task<ApiResponse<VendorRecon200Response>> Reconcile([Body] VendorReconRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
