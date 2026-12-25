# Cashfree API client for .NET

[![pipeline status](https://img.shields.io/gitlab/pipeline-status/payments%2Fapi%2Fcashfree?gitlab_url=https%3A%2F%2Fgit.lytvyn.org&branch=main)](https://git.lytvyn.org/payments/api/cashfree/-/pipelines)
[![coverage](https://img.shields.io/gitlab/pipeline-coverage/payments%2Fapi%2Fcashfree?gitlab_url=https%3A%2F%2Fgit.lytvyn.org&branch=main)](https://git.lytvyn.org/payments/api/cashfree/-/pipelines)
[![endpoints](https://img.shields.io/endpoint?url=https%3A%2F%2Fgit.lytvyn.org%2Fapi%2Fv4%2Fprojects%2Fpayments%252Fapi%252Fcashfree%2Fjobs%2Fartifacts%2Fmain%2Fraw%2FTestResults%2Fendpoints.json%3Fjob%3Dintegration-tests)](https://git.lytvyn.org/payments/api/cashfree/-/jobs/artifacts/main/raw/TestResults/endpoints.txt?job=integration-tests)
[![NuGet version](https://img.shields.io/nuget/v/PaymentProviders.Api.Cashfree)](https://www.nuget.org/packages/PaymentProviders.Api.Cashfree)
[![NuGet downloads](https://img.shields.io/nuget/dt/PaymentProviders.Api.Cashfree)](https://www.nuget.org/packages/PaymentProviders.Api.Cashfree)
[![license: MIT](https://img.shields.io/badge/license-MIT-blue)](https://git.lytvyn.org/payments/api/cashfree/-/blob/main/LICENSE)

A typed client for the [Cashfree Payment Gateway API](https://docs.cashfree.com/reference/pg-new-apis-endpoint), written
from the operations and models of the official Cashfree Python SDK: orders, payments, refunds, payment links, saved
instruments, settlements, reconciliation, disputes, eligibility and offers, Easy Split vendors and the payment simulator.

- **Sign-in handled for you.** The client sends the client id, the client secret and the API version with every call.
- **No exceptions for API errors.** Every call returns a response that holds either the result or Cashfree's error.
- **Runs almost anywhere.** Targets `netstandard2.0` and `net10.0`.

## Installation

```shell
dotnet add package PaymentProviders.Api.Cashfree
```

## Quick start

1. Sign in to the [Cashfree Merchant Dashboard](https://merchant.cashfree.com/merchants/login). Switch to Test mode for
   the sandbox.
2. Open Developers > API Keys ([direct link](https://merchant.cashfree.com/merchants/pg/developers/api-keys)) and
   generate a key. The page shows the App ID (the client id) and the Secret Key (the client secret).
3. Create an order:

```csharp
using PaymentProviders.Api.Cashfree;
using PaymentProviders.Api.Cashfree.Models;

var cashfree = CashfreeApiClient.Create(clientId, clientSecret);

var created = await cashfree.Orders.CreateAsync(new CreateOrderRequest
{
    OrderId = "order-1001",
    OrderAmount = 10.5m,
    OrderCurrency = "INR",
    CustomerDetails = new CustomerDetails { CustomerId = "customer-1", CustomerPhone = "9999999999" },
    OrderMeta = new OrderMeta { ReturnUrl = "https://example.com/return?order_id={order_id}" }
});

if (created.IsSuccess)
    Console.WriteLine(created.Value!.PaymentSessionId);
```

Hand the `PaymentSessionId` to the Cashfree checkout in your front end. The sandbox is the default environment; pass
`CashfreeEnvironment.Production` as the third argument to move real money. Create the client once and share it.

## Common tasks

### Get an order and its payments

```csharp
var order = await cashfree.Orders.GetAsync("order-1001");
var payments = await cashfree.Payments.ListAsync("order-1001");
```

### Capture or void an authorised payment

```csharp
var captured = await cashfree.Payments.AuthorizeAsync("order-1001", new AuthorizeOrderRequest
{
    Action = "CAPTURE",
    Amount = 10.5m
});
```

### Refund an order

```csharp
var refund = await cashfree.Refunds.CreateAsync("order-1001", new OrderCreateRefundRequest
{
    RefundId = "refund-1",
    RefundAmount = 5m
});
```

### Create a payment link

```csharp
var link = await cashfree.PaymentLinks.CreateAsync(new CreateLinkRequest
{
    LinkId = "link-1001",
    LinkAmount = 10.5m,
    LinkCurrency = "INR",
    LinkPurpose = "Invoice 1001",
    CustomerDetails = new LinkCustomerDetailsEntity { CustomerPhone = "9999999999" }
});
```

### Create a customer

```csharp
var customer = await cashfree.Customers.CreateAsync(new CreateCustomerRequest
{
    CustomerName = "Jane Doe",
    CustomerEmail = "jane.doe@example.com",
    CustomerPhone = "9999999999"
});
```

### List the saved cards of a customer

```csharp
var cards = await cashfree.Instruments.ListAsync("customer-1", "card");
```

### Read the settlements of an order

```csharp
var settlements = await cashfree.Settlements.GetByOrderAsync("order-1001");
```

## Handling responses

Calls return `CashfreeResponse<T>`; calls that answer without a body return `CashfreeResponse`.

| Member | Meaning |
|---|---|
| `IsSuccess` | `true` when Cashfree accepted the request |
| `StatusCode` | HTTP status code of the answer |
| `Value` | the answer, `null` when the call failed |
| `Error` | what Cashfree reported (`Type`, `Code`, `Message`, `Help`), `null` when the call succeeded |

```csharp
var response = await cashfree.Orders.GetAsync("order-1001");

if (!response.IsSuccess)
    Console.WriteLine($"{response.StatusCode}: {response.Error!.Code} {response.Error.Message}");
```

## Repeating a call safely

`CashfreeRequestOptions.IdempotencyKey` is sent as the `x-idempotency-key` header, so a call that failed or timed out can
be sent again with the same key without repeating its effect. `RequestId` is sent as `x-request-id` and helps Cashfree
support find the call:

```csharp
var key = Guid.NewGuid().ToString();
var created = await cashfree.Orders.CreateAsync(request, new CashfreeRequestOptions { IdempotencyKey = key });
```

## Cancellation and client settings

Every call takes an optional `CancellationToken`:

```csharp
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));

var order = await cashfree.Orders.GetAsync("order-1001", cancellationToken: timeout.Token);
```

The environment, the API version and the request timeout are settings. The third argument of the constructor takes your
own `HttpMessageHandler`, for example for a proxy:

```csharp
var client = new CashfreeApiClient(new CashfreeApiSettings
{
    ClientId = clientId,
    ClientSecret = clientSecret,
    Environment = CashfreeEnvironment.Production,
    ApiVersion = "2026-01-01",
    Timeout = TimeSpan.FromSeconds(30)
}, innerHandler: new HttpClientHandler { Proxy = proxy });
```

## Webhooks

Set the webhook URL in the Cashfree Merchant Dashboard. Cashfree sends the `x-webhook-signature` and
`x-webhook-timestamp` headers; the signature is the Base64 text of the HMAC-SHA256, keyed with your client secret, of the
timestamp followed by the raw body:

```csharp
using PaymentProviders.Api.Cashfree.Webhooks;

var verifier = new CashfreeWebhookVerifier(clientSecret);

app.MapPost("/cashfree/webhooks", async (HttpRequest request) =>
{
    using var reader = new StreamReader(request.Body);
    var body = await reader.ReadToEndAsync();

    if (!verifier.Verify(request.Headers["x-webhook-signature"], request.Headers["x-webhook-timestamp"], body))
        return Results.Unauthorized();

    var webhook = CashfreeWebhookVerifier.Parse(body);
    if (webhook.Type == CashfreeWebhookEventTypes.PaymentSuccess)
    {
        var payment = webhook.Data!.Payment!;
        // fulfil webhook.Data.Order!.OrderId when payment.PaymentStatus is "SUCCESS"
    }

    return Results.Ok();
});
```

The event is a typed object: `Type` is one of the `CashfreeWebhookEventTypes` constants (`PaymentSuccess`, `PaymentFailed`,
`PaymentUserDropped`, `RefundStatus`, `SettlementSuccess`, `DisputeCreated`, `DisputeUpdated`, `DisputeClosed`,
`PaymentLink`, `InstrumentActive`), and `Data` holds the order, payment, refund, settlement, dispute or instrument the
event is about. Members the library does not model are kept in `Data.Other`. To send the events of one order to a
different URL, set `OrderMeta.NotifyUrl` when creating it.

Verify the body exactly as received: a body that is parsed and written again no longer matches the signature.

## Logging

Implement [`IApiLogger`](https://git.lytvyn.org/payments/api/core/-/blob/main/PaymentProviders.Api.Core/IApiLogger.cs)
to see every request and response:

```csharp
using PaymentProviders.Api.Core;

public class ConsoleApiLogger : IApiLogger
{
    public Task LogAsync(ApiLogItem item)
    {
        Console.WriteLine($"{item.Request?.Method} {item.Request?.Uri} -> {(int?)item.Response?.StatusCode} in {item.Duration.TotalMilliseconds:F0} ms");
        return Task.CompletedTask;
    }
}
```

```csharp
var cashfree = new CashfreeApiClient(settings, new ConsoleApiLogger());
```

> **Careful:** headers and bodies contain your client secret and your customers' data. Do not write them to logs as they are.

## Running the tests

The unit tests need no Cashfree account:

```shell
dotnet test PaymentProviders.Api.Cashfree.UnitTests
```

Integration tests call the Cashfree sandbox. They create orders, payments (with the sandbox UPI IDs
`testsuccess@gocash` and `testfailure@gocash`) and refunds, so they are skipped unless sandbox credentials are
configured:

| Variable | Meaning |
|---|---|
| `CASHFREE_CLIENT_ID` | client id (App ID) of a sandbox account |
| `CASHFREE_CLIENT_SECRET` | client secret of that account |
| `CASHFREE_KEY_FILE` | optional, a JSON file with `clientId` and `clientSecret` instead of the two variables |
| `WEBHOOK_INBOX_URL`, `WEBHOOK_INBOX_TOKEN` | optional, a public inbox that receives real webhooks; without it the delivery tests are skipped |

```shell
dotnet test PaymentProviders.Api.Cashfree.IntegrationTests
```

Every endpoint of the client is called, or listed with the reason in `SandboxLimits.cs`; the run writes
`endpoints.txt` with one line per endpoint, and the endpoints badge above is built from it. Webhook event types that the
sandbox cannot send are listed with their reason in `WebhookLimits.cs`.

## Test coverage

The client is covered by unit tests only. Its endpoints were not exercised against a live sandbox, and receiving real
webhooks was not verified, because Cashfree registration does not accept Ukrainian (+380) phone numbers. Request and response models follow the provider's published API
specification, so expect to find differences when you run it against a real account, and please report them.

## License

[MIT](LICENSE)
