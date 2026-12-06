using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Configurations for the products like One Click Checkout, Verify and Pay, if they are enabled for your account.</summary>
public class OrderEntityProducts
{
    /// <summary>Configurations for this feature.</summary>
    [JsonProperty("one_click_checkout")]
    public ProductDetailsEntity? OneClickCheckout { get; set; }

    /// <summary>Configurations for this feature.</summary>
    [JsonProperty("verify_pay")]
    public ProductDetailsEntity? VerifyPay { get; set; }
}
