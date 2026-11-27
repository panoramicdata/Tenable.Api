using Refit;
using Tenable.Api.Handlers;
using Tenable.Api.Serialization;

namespace Tenable.Api;

/// <summary>
/// The shared base of every Tenable client: one HTTP pipeline (authentication, retries, optional read-only guard) and the
/// Refit settings every endpoint group is created with.
/// </summary>
/// <remarks>
/// Non-success responses raise <see cref="TenableApiException"/>; a failure to send raises the transport's own exception
/// (such as <see cref="HttpRequestException"/>, or <see cref="TimeoutException"/> when an attempt exceeds the timeout). A
/// client is thread-safe and intended to be long-lived; dispose it when done.
/// </remarks>
public abstract class TenableClientBase : IDisposable
{
	private readonly HttpMessageHandler _pipeline;
	private readonly HttpClient _httpClient;

	private protected TenableClientBase(TenableClientOptions options, HttpMessageHandler innerHandler)
	{
		ArgumentNullException.ThrowIfNull(innerHandler);
		Validated(options);
		BaseAddress = CreateBaseAddress(options.EffectiveBaseUrl);
		_pipeline = CreatePipeline(options, BaseAddress, innerHandler);
		_httpClient = new HttpClient(_pipeline, disposeHandler: false)
		{
			BaseAddress = BaseAddress,
			// The per-attempt timeout is applied inside RetryHandler so retries and Retry-After waits are not cut short.
			Timeout = System.Threading.Timeout.InfiniteTimeSpan
		};
	}

	/// <summary>The base address every endpoint path is appended to, always ending in <c>/</c>.</summary>
	public Uri BaseAddress { get; }

	/// <summary>The Refit settings shared by every endpoint group.</summary>
	internal static RefitSettings Settings { get; } = new()
	{
		ContentSerializer = new TenableContentSerializer(),
		// Interface paths are relative (no leading slash) so they append to a path-prefixed BaseUrl.
		UrlResolution = UrlResolutionMode.Rfc3986,
		UrlParameterFormatter = new TenableUrlParameterFormatter(),
		// OpenAPI's default for a query array (style form, explode true) is one parameter per item (ids=1&ids=2), which is
		// what the Tenable definitions declare; Refit's default joins the items with commas. An operation declaring
		// explode false marks its property [Query(CollectionFormat.Csv)].
		CollectionFormat = CollectionFormat.Multi,
		FormUrlEncodedParameterFormatter = new TenableFormFormatter(),
		// Unbuffered, Refit sends a serialized body as a read-once push stream, which cannot be retried.
		Buffered = true,
		ExceptionFactory = response => new ValueTask<Exception?>(TenableErrorMapper.CreateAsync(response)),
		// Refit would wrap every exception thrown while sending in its ApiRequestException; surface them as themselves
		// (TimeoutException, HttpRequestException, ObjectDisposedException...), as documented.
		TransportExceptionFactory = static (_, exception, _) => exception
	};

	internal T For<T>() => RestService.For<T>(_httpClient, Settings);

	/// <inheritdoc />
	public void Dispose()
	{
		_httpClient.Dispose();
		_pipeline.Dispose();
		GC.SuppressFinalize(this);
	}

	// Validation comes before the transport is created, so invalid options do not leave an undisposed network handler.
	private protected static TOptions Validated<TOptions>(TOptions options)
		where TOptions : TenableClientOptions
	{
		ArgumentNullException.ThrowIfNull(options);
		options.Validate();
		return options;
	}

	// Trimmed as validation parsed it: appending the slash to untrimmed text would put a %20 segment in every path.
	private static Uri CreateBaseAddress(string baseUrl)
	{
		var trimmed = baseUrl.Trim();
		return new(trimmed.EndsWith('/') ? trimmed : trimmed + "/");
	}

	private static HttpMessageHandler CreatePipeline(TenableClientOptions options, Uri baseAddress, HttpMessageHandler innerHandler)
	{
		HttpMessageHandler handler = new RetryHandler(options) { InnerHandler = innerHandler };
		handler = new AuthenticationHandler(options.AuthenticationHeaders()) { InnerHandler = handler };
		if (options.IsReadOnly)
		{
			handler = new ReadOnlyHandler(baseAddress, options.IsReadOnlyPost, options.IsSideEffectGet) { InnerHandler = handler };
		}

		return handler;
	}
}
