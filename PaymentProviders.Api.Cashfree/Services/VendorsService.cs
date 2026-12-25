using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Cashfree.Models;
using PaymentProviders.Api.Cashfree.Transport;

namespace PaymentProviders.Api.Cashfree.Services;

public sealed partial class VendorsService
{
    private readonly CashfreeTransport _transport;

    internal VendorsService(CashfreeTransport transport) => _transport = transport;

    /// <summary>Create Adjustment. The Create Adjustment API will create a adjustment request either from vendor to the merchant or from merchant to the vendor.</summary>
    public Task<CashfreeResponse<VendorAdjustmentSuccessResponse>> CreateAdjustmentAsync(string vendorId, VendorAdjustmentRequest? request = null, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.VendorsApi.CreateAdjustment(vendorId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create On Demand Transfer. The Create On Demand Transfer API will create a new on-demand request either from to the merchant or from to the vendor.</summary>
    public Task<CashfreeResponse<AdjustVendorBalanceResponse>> CreateOnDemandTransferAsync(string vendorId, AdjustVendorBalanceRequest? request = null, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.VendorsApi.CreateOnDemandTransfer(vendorId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create vendor. Use this API to create a new vendor to your EasySplit account along with the KYC details. Provide KYC details such as account_type, business_type, gst, cin, pan, passport number and so on.</summary>
    public Task<CashfreeResponse<CreateVendorResponse>> CreateAsync(CreateVendorRequest? request = null, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.VendorsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Download Vendor Documents. Use this API to download the uploaded KYC documents of that particular vendor. Provide the document type. Click the link from the sample request to download the KYC document.</summary>
    public Task<CashfreeResponse<VendorDocumentDownloadResponse>> DownloadDocumentAsync(string vendorId, string docType, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.VendorsApi.DownloadDocument(vendorId, docType, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get Vendor All Details. Use this API to get the details of a specific vendor associated with your Easy Split account.</summary>
    public Task<CashfreeResponse<VendorEntity>> GetAsync(string vendorId, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.VendorsApi.Get(vendorId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update vendor Details. Use this API to edit the existing vendor details added to your EasySplit account. You can edit vendor details such as name, email, phone number, upi details, and any of the KYC details.</summary>
    public Task<CashfreeResponse<UpdateVendorResponse>> UpdateAsync(string vendorId, UpdateVendorRequest? request = null, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.VendorsApi.Update(vendorId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get On Demand Balance. This API fetches the available amount with the merchant, vendor, and the unsettled amount for the merchant as well as the vendor.</summary>
    public Task<CashfreeResponse<VendorBalance>> GetBalanceAsync(string vendorId, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.VendorsApi.GetBalance(vendorId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get Vendor Balance Transfer Charges. This API returns the applicable service charge and service tax for a vendor balance transfer, based on the provided amount and rate type.</summary>
    public Task<CashfreeResponse<VendorBalanceTransferCharges>> GetBalanceTransferChargesAsync(string amount, string rateType, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.VendorsApi.GetBalanceTransferCharges(amount, CashfreeQuery.From(null).Add("rate_type", rateType).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get Vendor All Documents Status. Use this API to fetch the details of all the KYC details of a particular vendor.</summary>
    public Task<CashfreeResponse<VendorDocumentsResponse>> ListDocumentsAsync(string vendorId, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.VendorsApi.ListDocuments(vendorId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Vendor Reconciliation API. This API allows you to fetch vendor reconciliation details by using different filters. Use the appropriate filters based on your requirements. After you receive a VENDOR_SETTLEMENT_SUCCESS webhook confirmation, wait 15 minutes before you call this API endpoint. - View Split Order Details Using Settlement ID: Retrieve details of split orders within a settlement by Settlement ID. - Vendor Recon for a Time Period: Fetch reconciliation details for all vendors within a specific time interval. - Vendor Recon Using Vendor ID &amp; Time Interval: Get reconciliation details for a specific vendor within a given time interval.</summary>
    public Task<CashfreeResponse<VendorRecon200Response>> ReconcileAsync(VendorReconRequest request, CashfreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.VendorsApi.Reconcile(request, _transport.Headers(requestOptions), cancellationToken));
}
