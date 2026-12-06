namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>The action to complete the payment. - link: Redirect the customer to <c>data.url</c> using a browser or in-app webview. - post: Render a native UI, collect required input, and POST it to <c>data.url</c>. - form: Render the form from <c>data.payload</c> and auto-submit it to <c>data.url</c>. - custom: Follow integration-specific instructions or SDK handling.</summary>
public static class PayOrderEntityAction
{
    public const string Link = "link";

    public const string Post = "post";

    public const string Custom = "custom";

    public const string Form = "form";
}
