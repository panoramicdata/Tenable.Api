namespace Tenable.Api.Handlers;

/// <summary>
/// Adds the client's authentication headers to every request, replacing any value already set. The headers are copied at
/// construction.
/// </summary>
internal sealed class AuthenticationHandler(IReadOnlyList<KeyValuePair<string, string>> headers) : DelegatingHandler
{
	private readonly KeyValuePair<string, string>[] _headers = [.. headers];

	/// <inheritdoc />
	protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		foreach (var (name, value) in _headers)
		{
			request.Headers.Remove(name);
			// Without validation: Tenable ASM sends a bare key in Authorization, with no scheme.
			request.Headers.TryAddWithoutValidation(name, value);
		}

		return base.SendAsync(request, cancellationToken);
	}
}
