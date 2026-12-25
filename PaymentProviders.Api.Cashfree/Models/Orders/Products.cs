using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Use this to set configurations for the products like One Click Checkout, Verify and Pay, if they are enabled for your account.</summary>
public class Products
{
    /// <summary>Specify the required configurations for this feature.</summary>
    [JsonProperty("one_click_checkout")]
    public ProductDetails? OneClickCheckout { get; set; }

    /// <summary>Specify the required configurations for this feature.</summary>
    [JsonProperty("verify_pay")]
    public ProductDetails? VerifyPay { get; set; }
}
