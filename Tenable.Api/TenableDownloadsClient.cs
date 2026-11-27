namespace Tenable.Api;

/// <summary>
/// Client for the Tenable Downloads API, which lists product download pages and their files.
/// </summary>
/// <remarks>
/// Authenticates with a Downloads bearer token (<see cref="TenableDownloadsClientOptions"/>). Retries, read-only mode, errors and disposal are described on <see cref="TenableClientBase"/>.
/// </remarks>
public sealed partial class TenableDownloadsClient : TenableClientBase
{
	/// <summary>Creates a client.</summary>
	/// <param name="options">Connection options.</param>
	public TenableDownloadsClient(TenableDownloadsClientOptions options) : base(options, TenableTransport.Create(Validated(options)))
	{
	}

	/// <summary>
	/// Creates a client that sends requests through <paramref name="innerHandler"/> (for example a proxy-aware or
	/// instrumented handler). The client takes ownership of the handler and disposes it. Certificate options are ignored:
	/// configure certificate validation on the handler instead.
	/// </summary>
	/// <param name="options">Connection options.</param>
	/// <param name="innerHandler">The handler that sends requests to the network.</param>
	public TenableDownloadsClient(TenableDownloadsClientOptions options, HttpMessageHandler innerHandler) : base(options, innerHandler)
	{
	}
}
