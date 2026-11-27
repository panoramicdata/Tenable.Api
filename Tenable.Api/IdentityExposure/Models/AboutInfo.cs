using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>The version and host name of an Identity Exposure instance (<c>GET api/about</c>).</summary>
public sealed class AboutInfo
{
	/// <summary>The version of Tenable Identity Exposure, for example <c>v3.126.0</c> (<c>version</c>).</summary>
	[JsonPropertyName("version")]
	public string? Version { get; init; }

	/// <summary>The hostname of the Tenable Identity Exposure instance (<c>hostname</c>).</summary>
	[JsonPropertyName("hostname")]
	public string? Hostname { get; init; }

	/// <summary>Whether the instance is a SaaS deployment (<c>isSaaSDeployment</c>).</summary>
	[JsonPropertyName("isSaaSDeployment")]
	public bool? IsSaasDeployment { get; init; }
}
