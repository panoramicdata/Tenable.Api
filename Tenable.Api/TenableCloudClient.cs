namespace Tenable.Api;

/// <summary>
/// Client for the Tenable One cloud APIs at <c>cloud.tenable.com</c>. Each product is a property (<see cref="VulnerabilityManagement"/>, <see cref="Platform"/>, <see cref="WebAppScanning"/>, <see cref="Mssp"/>, <see cref="ExposureManagement"/>, <see cref="PciAsv"/>) whose endpoint groups are created on first use.
/// </summary>
/// <remarks>
/// Authenticates with an API key pair (<see cref="TenableCloudClientOptions"/>). Retries, read-only mode, errors and disposal are described on <see cref="TenableClientBase"/>.
/// </remarks>
public sealed partial class TenableCloudClient : TenableClientBase
{
	/// <summary>Creates a client.</summary>
	/// <param name="options">Connection options.</param>
	public TenableCloudClient(TenableCloudClientOptions options) : base(options, TenableTransport.Create(Validated(options)))
	{
	}

	/// <summary>
	/// Creates a client that sends requests through <paramref name="innerHandler"/> (for example a proxy-aware or
	/// instrumented handler). The client takes ownership of the handler and disposes it. Certificate options are ignored:
	/// configure certificate validation on the handler instead.
	/// </summary>
	/// <param name="options">Connection options.</param>
	/// <param name="innerHandler">The handler that sends requests to the network.</param>
	public TenableCloudClient(TenableCloudClientOptions options, HttpMessageHandler innerHandler) : base(options, innerHandler)
	{
	}

	/// <summary>The VulnerabilityManagement endpoint groups.</summary>
	public VulnerabilityManagement.VulnerabilityManagementApi VulnerabilityManagement => field ??= new(this);

	/// <summary>The Platform endpoint groups.</summary>
	public Platform.PlatformApi Platform => field ??= new(this);

	/// <summary>The WebAppScanning endpoint groups.</summary>
	public WebAppScanning.WebAppScanningApi WebAppScanning => field ??= new(this);

	/// <summary>The Mssp endpoint groups.</summary>
	public Mssp.MsspApi Mssp => field ??= new(this);

	/// <summary>The ExposureManagement endpoint groups.</summary>
	public ExposureManagement.ExposureManagementApi ExposureManagement => field ??= new(this);

	/// <summary>The PciAsv endpoint groups.</summary>
	public PciAsv.PciAsvApi PciAsv => field ??= new(this);
}
