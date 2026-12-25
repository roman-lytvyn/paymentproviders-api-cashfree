using Newtonsoft.Json;
using PaymentProviders.Api.Cashfree.Transport;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Optional meta details to control how the customer pays and how payment journey completes.</summary>
public class OrderMeta
{
    /// <summary>This is the URL to which the customer will be redirected after the payment reaches a terminal state (success, failed or cancelled). We recommend keeping context of <c>order_id</c> in your <c>return_url</c> so that you can identify the order when customer lands on your page. Cashfree triggers a GET request to this URL. Maximum URL length: 250 characters.</summary>
    [JsonProperty("return_url")]
    public string? ReturnUrl { get; set; }

    /// <summary>Notification URL for server-server communication. Useful when user's connection drops while re-directing. NotifyUrl should be an https URL. Maximum length: 250.</summary>
    [JsonProperty("notify_url")]
    public string? NotifyUrl { get; set; }

    /// <summary>Specifies the allowed payment modes for this order. To restrict payment options, provide a comma-separated list of values from the following options: <c>cc</c>, <c>dc</c>, <c>ccc</c>, <c>ppc</c>, <c>nb</c>, <c>upi</c>, <c>paypal</c>, <c>app</c>, <c>paylater</c>, <c>cardlessemi</c>, <c>dcemi</c>, <c>ccemi</c>, <c>banktransfer</c>, <c>applepay</c>. Leave this field blank to display all available payment methods.</summary>
    [JsonProperty("payment_methods")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? PaymentMethods { get; set; }

    /// <summary>Allowed payment modes for this order. Along with multiple filters for cards can be added to this key. And this filtering will be honoured during transaction creation.</summary>
    [JsonProperty("payment_methods_filters")]
    public OrderMetaPaymentMethodsFilters? PaymentMethodsFilters { get; set; }

    /// <summary>Allow or deny specific offers.</summary>
    [JsonProperty("offer_filters")]
    public OrderMetaOfferFilters? OfferFilters { get; set; }

    /// <summary>Set the priority of UPI apps that you want to show for this order. Pass values in list among following options - "gpay","phonepe","paytm","navi","cred","supermoney","amazonpay","bhim","mobikwik","airtel","popclub","kiwi".</summary>
    [JsonProperty("upi_app_priority")]
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? UpiAppPriority { get; set; }
}
