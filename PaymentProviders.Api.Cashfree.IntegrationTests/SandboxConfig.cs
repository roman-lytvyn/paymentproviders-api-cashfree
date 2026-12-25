using System.Text.Json;

namespace PaymentProviders.Api.Cashfree.IntegrationTests;

/// <summary>
/// Credentials of the Cashfree sandbox account the integration tests run against, from the environment variables
/// <c>CASHFREE_CLIENT_ID</c> and <c>CASHFREE_CLIENT_SECRET</c>, or from a JSON file named by <c>CASHFREE_KEY_FILE</c>
/// with the members <c>clientId</c> and <c>clientSecret</c>. Only sandbox credentials are used: the client is created
/// for the sandbox environment, so a production key is rejected by Cashfree.
/// </summary>
public static class SandboxConfig
{
	public static string? ClientId => Read("CASHFREE_CLIENT_ID") ?? FromFile("clientId");

	public static string? ClientSecret => Read("CASHFREE_CLIENT_SECRET") ?? FromFile("clientSecret");

	public static bool IsConfigured => ClientId != null && ClientSecret != null;

	private static string? Read(string name)
	{
		var value = Environment.GetEnvironmentVariable(name);
		return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
	}

	private static string? FromFile(string member)
	{
		var path = Read("CASHFREE_KEY_FILE");
		if (path == null || !File.Exists(path))
			return null;

		using var document = JsonDocument.Parse(File.ReadAllText(path));
		foreach (var property in document.RootElement.EnumerateObject())
			if (string.Equals(property.Name, member, StringComparison.OrdinalIgnoreCase) && property.Value.ValueKind == JsonValueKind.String)
				return string.IsNullOrWhiteSpace(property.Value.GetString()) ? null : property.Value.GetString()!.Trim();
		return null;
	}
}
