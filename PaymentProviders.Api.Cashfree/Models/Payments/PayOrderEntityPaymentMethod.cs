namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>The payment method used for this transaction. - netbanking: Net banking payment. - card: Credit or debit card payment. - upi: UPI payment via collect, intent, or QR code. - app: Wallet-based payment. - cardless_emi: Cardless EMI payment. - paylater: Pay later payment. - banktransfer: Direct bank transfer payment. - applepay: Apple Pay payment.</summary>
public static class PayOrderEntityPaymentMethod
{
    public const string Netbanking = "netbanking";

    public const string Card = "card";

    public const string Upi = "upi";

    public const string App = "app";

    public const string CardlessEmi = "cardless_emi";

    public const string Paylater = "paylater";

    public const string Banktransfer = "banktransfer";

    public const string Applepay = "applepay";
}
