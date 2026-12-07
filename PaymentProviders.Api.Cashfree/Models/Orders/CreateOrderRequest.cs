using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Request body to create an order at Cashfree.</summary>
public class CreateOrderRequest
{
    /// <summary>Order identifier present in your system. Alphanumeric, '_' and '-' only.</summary>
    [JsonProperty("order_id")]
    public string? OrderId { get; set; }

    /// <summary>Bill amount for the order. Provide upto two decimals. 10.15 means Rs 10 and 15 paisa. For orders in non-INR currency, please refer to supported amounts per currency.</summary>
    [JsonProperty("order_amount")]
    public decimal? OrderAmount { get; set; }

    /// <summary>Currency for the order. INR if left empty. For support currency list, refer here. Submit Support Form to enable new currencies.</summary>
    [JsonProperty("order_currency")]
    public string? OrderCurrency { get; set; }

    /// <summary>The cart details that are necessary like shipping address, billing address and more.</summary>
    [JsonProperty("cart_details")]
    public CartDetails? CartDetails { get; set; }

    /// <summary>The customer details that are necessary. Note that you can pass dummy details if your use case does not require the customer details.</summary>
    [JsonProperty("customer_details")]
    public CustomerDetails? CustomerDetails { get; set; }

    /// <summary>Use this if you are creating an order for cashfree's softPOS.</summary>
    [JsonProperty("terminal")]
    public TerminalDetails? Terminal { get; set; }

    /// <summary>Optional meta details to control how the customer pays and how payment journey completes.</summary>
    [JsonProperty("order_meta")]
    public OrderMeta? OrderMeta { get; set; }

    /// <summary>Time after which the order expires. Customers will not be able to make the payment beyond the time specified here. We store timestamps in IST, but you can provide them in a valid ISO 8601 time format. Example 2021-07-02T10:20:12+05:30 for IST, 2021-07-02T10:20:12Z for UTC</summary>
    [JsonProperty("order_expiry_time")]
    public string? OrderExpiryTime { get; set; }

    /// <summary>Order note for reference.</summary>
    [JsonProperty("order_note")]
    public string? OrderNote { get; set; }

    /// <summary>Custom Tags in the form of {"key":"value"} which can be passed for an order. A maximum of 10 tags can be added.</summary>
    [JsonProperty("order_tags")]
    public Dictionary<string, string>? OrderTags { get; set; }

    /// <summary>If you have Easy split enabled in your Cashfree account then you can use this option to split the order amount.</summary>
    [JsonProperty("order_splits")]
    public List<VendorSplit>? OrderSplits { get; set; }

    /// <summary>Use this to set configurations for the products like One Click Checkout, Verify and Pay, if they are enabled for your account.</summary>
    [JsonProperty("products")]
    public Products? Products { get; set; }
}
