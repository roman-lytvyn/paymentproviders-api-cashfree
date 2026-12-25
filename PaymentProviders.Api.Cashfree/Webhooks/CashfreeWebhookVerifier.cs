using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using PaymentProviders.Api.Cashfree.Transport;

namespace PaymentProviders.Api.Cashfree.Webhooks;

/// <summary>
/// Checks that a webhook comes from Cashfree: the <c>x-webhook-signature</c> header holds the Base64 text of the
/// HMAC-SHA256, keyed with the client secret, of the <c>x-webhook-timestamp</c> header followed by the raw body.
/// </summary>
public class CashfreeWebhookVerifier
{
	private readonly string _clientSecret;

	public CashfreeWebhookVerifier(string clientSecret)
	{
		if (string.IsNullOrWhiteSpace(clientSecret))
			throw new ArgumentException("ClientSecret is required.", nameof(clientSecret));

		_clientSecret = clientSecret;
	}

	/// <summary>Checks the signature only.</summary>
	/// <param name="signature">Value of the <c>x-webhook-signature</c> header.</param>
	/// <param name="timestamp">Value of the <c>x-webhook-timestamp</c> header.</param>
	/// <param name="body">The request body exactly as received; it must not be parsed and written again.</param>
	public bool Verify(string? signature, string? timestamp, string? body)
	{
		if (string.IsNullOrEmpty(signature) || string.IsNullOrEmpty(timestamp))
			return false;

		using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(_clientSecret));
		var expected = Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(timestamp + body)));
		return Equal(expected, signature!);
	}

	/// <summary>Reads a verified webhook.</summary>
	public static CashfreeWebhookEvent Parse(string body) =>
		JsonConvert.DeserializeObject<CashfreeWebhookEvent>(body, CashfreeTransport.JsonSettings)
		?? throw new ArgumentException("The body holds no webhook.", nameof(body));

	private static bool Equal(string expected, string signature)
	{
		var a = Encoding.UTF8.GetBytes(expected);
		var b = Encoding.UTF8.GetBytes(signature);
		if (a.Length != b.Length)
			return false;

		var difference = 0;
		for (var i = 0; i < a.Length; i++)
			difference |= a[i] ^ b[i];
		return difference == 0;
	}
}
