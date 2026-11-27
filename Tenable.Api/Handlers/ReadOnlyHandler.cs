namespace Tenable.Api.Handlers;

/// <summary>
/// Refuses, before anything is sent, every request a read-only client must not make: anything but GET and HEAD, except a
/// POST the client's options name as read-only.
/// </summary>
internal sealed class ReadOnlyHandler(Uri baseUri, Func<string, bool> isReadOnlyPost) : DelegatingHandler
{
	/// <inheritdoc />
	protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		if (!IsAllowed(request))
		{
			throw new TenableReadOnlyException(request.Method.Method, request.RequestUri!.GetLeftPart(UriPartial.Path));
		}

		return base.SendAsync(request, cancellationToken);
	}

	private bool IsAllowed(HttpRequestMessage request)
	{
		if (request.Method == HttpMethod.Get || request.Method == HttpMethod.Head)
		{
			return true;
		}

		return request.Method == HttpMethod.Post
			&& RelativePath.Of(baseUri, request.RequestUri!) is { } relative
			&& isReadOnlyPost(relative.TrimEnd('/'));
	}
}
