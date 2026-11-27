using System.Text.Json.Serialization;

namespace Tenable.Api.Enclave.Models;

/// <summary>The products (blades) of an Enclave licence.</summary>
/// <typeparam name="T">What is reported for each product.</typeparam>
public sealed class LicenseBlades<T>
{
	/// <summary>Security Center (<c>sc</c>).</summary>
	[JsonPropertyName("sc")]
	public T? SecurityCenter { get; init; }

	/// <summary>Container Security (<c>consec</c>).</summary>
	[JsonPropertyName("consec")]
	public T? ContainerSecurity { get; init; }

	/// <summary>Web App Scanning (<c>was</c>).</summary>
	[JsonPropertyName("was")]
	public T? WebAppScanning { get; init; }
}
