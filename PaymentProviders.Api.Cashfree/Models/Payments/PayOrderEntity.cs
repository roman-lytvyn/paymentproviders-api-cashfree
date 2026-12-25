using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Order pay response once you create a transaction for that order.</summary>
public class PayOrderEntity
{
    /// <summary>Total amount payable.</summary>
    [JsonProperty("payment_amount")]
    public decimal? PaymentAmount { get; set; }

    /// <summary>Payment identifier created by Cashfree.</summary>
    [JsonProperty("cf_payment_id")]
    public string? CfPaymentId { get; set; }

    /// <summary>The payment method used for this transaction. - netbanking: Net banking payment. - card: Credit or debit card payment. - upi: UPI payment via collect, intent, or QR code. - app: Wallet-based payment. - cardless_emi: Cardless EMI payment. - paylater: Pay later payment. - banktransfer: Direct bank transfer payment. - applepay: Apple Pay payment.</summary>
    /// <seealso cref="PayOrderEntityPaymentMethod"/>
    [JsonProperty("payment_method")]
    public string? PaymentMethod { get; set; }

    /// <summary>The channel used for the payment method. - link: Redirect-based flow where the customer is taken to an external page. - post: Native OTP flow where the merchant renders a custom UI to collect OTP. - collect: UPI collect request sent to the customer's VPA. - qrcode: UPI QR code for the customer to scan. - podQrCode: Pay on delivery QR code.</summary>
    /// <seealso cref="PayOrderEntityChannel"/>
    [JsonProperty("channel")]
    public string? Channel { get; set; }

    /// <summary>The action to complete the payment. - link: Redirect the customer to <c>data.url</c> using a browser or in-app webview. - post: Render a native UI, collect required input, and POST it to <c>data.url</c>. - form: Render the form from <c>data.payload</c> and auto-submit it to <c>data.url</c>. - custom: Follow integration-specific instructions or SDK handling.</summary>
    /// <seealso cref="PayOrderEntityAction"/>
    [JsonProperty("action")]
    public string? Action { get; set; }

    /// <summary>The data object of Order Pay API.</summary>
    [JsonProperty("data")]
    public OrderPayData? Data { get; set; }
}
