using System.Net;
using Newtonsoft.Json.Linq;

namespace PaymentProviders.Api.Cashfree.Transport;

internal sealed partial class CashfreeTransport
{
	public IDictionary<string, string> Headers(CashfreeRequestOptions? requestOptions)
	{
		var headers = new Dictionary<string, string>();
		if (!string.IsNullOrEmpty(requestOptions?.IdempotencyKey))
			headers["x-idempotency-key"] = requestOptions!.IdempotencyKey!;
		if (!string.IsNullOrEmpty(requestOptions?.RequestId))
			headers["x-request-id"] = requestOptions!.RequestId!;
		return headers;
	}

	// { type, code, message, help }
	private static CashfreeError ParseError(string? body, HttpStatusCode status)
	{
		if (ReadObject(body) is { } json)
		{
			var error = new CashfreeError
			{
				Type = Value(json, "type"),
				Code = Value(json, "code"),
				Message = Value(json, "message"),
				Help = Value(json, "help")
			};

			if (error.Code != null || error.Message != null)
				return error;
		}

		return Unreadable(string.IsNullOrWhiteSpace(body) ? status.ToString() : body!);
	}

	private static string? Value(JObject json, string name) =>
		json[name] is { Type: JTokenType.String } token && token.ToString().Length > 0 ? token.ToString() : null;

	private static CashfreeError Unreadable(string message) => new() { Message = message };
}
