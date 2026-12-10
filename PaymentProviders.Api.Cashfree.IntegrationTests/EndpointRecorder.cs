using System.Collections.Concurrent;

namespace PaymentProviders.Api.Cashfree.IntegrationTests;

/// <summary>Remembers every request the tests send and the status Cashfree answered with.</summary>
public sealed class EndpointRecorder : DelegatingHandler
{
	public static ConcurrentQueue<(string Method, string Path, int Status)> Calls { get; } = new();

	public EndpointRecorder() : base(new PacedHandler(new HttpClientHandler()))
	{
	}

	protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		var response = await base.SendAsync(request, cancellationToken);
		var path = request.RequestUri!.AbsolutePath;
		// Every endpoint lives below /pg; the client's operations are named without it.
		if (path.StartsWith("/pg/", StringComparison.Ordinal))
			path = path.Substring(3);
		Calls.Enqueue((request.Method.Method, path, (int)response.StatusCode));
		return response;
	}
}
