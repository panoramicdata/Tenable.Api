namespace Tenable.Api;

/// <summary>
/// Client for the Tenable Enclave Security APIs (Container Security and the Enclave platform). Each group of endpoints is a property, created on first use.
/// </summary>
/// <remarks>
/// Authenticates with an Enclave API key (<see cref="TenableEnclaveClientOptions"/>). Retries, read-only mode, errors and disposal are described on <see cref="TenableClientBase"/>.
/// </remarks>
public sealed partial class TenableEnclaveClient : TenableClientBase
{
	/// <summary>Creates a client.</summary>
	/// <param name="options">Connection options.</param>
	public TenableEnclaveClient(TenableEnclaveClientOptions options) : base(options, TenableTransport.Create(Validated(options)))
	{
	}

	/// <summary>
	/// Creates a client that sends requests through <paramref name="innerHandler"/> (for example a proxy-aware or
	/// instrumented handler). The client takes ownership of the handler and disposes it. Certificate options are ignored:
	/// configure certificate validation on the handler instead.
	/// </summary>
	/// <param name="options">Connection options.</param>
	/// <param name="innerHandler">The handler that sends requests to the network.</param>
	public TenableEnclaveClient(TenableEnclaveClientOptions options, HttpMessageHandler innerHandler) : base(options, innerHandler)
	{
	}
}
