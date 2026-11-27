namespace Tenable.Api;

/// <summary>
/// Client for the Tenable Identity Exposure API of one instance. Each group of endpoints is a property, created on first use.
/// </summary>
/// <remarks>
/// Authenticates with an Identity Exposure API key (<see cref="TenableIdentityExposureClientOptions"/>). Retries, read-only mode, errors and disposal are described on <see cref="TenableClientBase"/>.
/// </remarks>
public sealed partial class TenableIdentityExposureClient : TenableClientBase
{
	/// <summary>Creates a client.</summary>
	/// <param name="options">Connection options.</param>
	public TenableIdentityExposureClient(TenableIdentityExposureClientOptions options) : base(options, TenableTransport.Create(Validated(options)))
	{
	}

	/// <summary>
	/// Creates a client that sends requests through <paramref name="innerHandler"/> (for example a proxy-aware or
	/// instrumented handler). The client takes ownership of the handler and disposes it. Certificate options are ignored:
	/// configure certificate validation on the handler instead.
	/// </summary>
	/// <param name="options">Connection options.</param>
	/// <param name="innerHandler">The handler that sends requests to the network.</param>
	public TenableIdentityExposureClient(TenableIdentityExposureClientOptions options, HttpMessageHandler innerHandler) : base(options, innerHandler)
	{
	}
}
