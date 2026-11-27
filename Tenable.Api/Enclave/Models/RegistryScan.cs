using System.Text.Json.Serialization;

namespace Tenable.Api.Enclave.Models;

/// <summary>A Container Security registry scan: which scanner scans which registry, and when.</summary>
public sealed class RegistryScan
{
	/// <summary>The scan ID (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public string? Id { get; init; }

	/// <summary>The scanner that runs the scan (<c>scanner_id</c>).</summary>
	[JsonPropertyName("scanner_id")]
	public string? ScannerId { get; init; }

	/// <summary>The scan name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The registry URL (<c>registry_url</c>).</summary>
	[JsonPropertyName("registry_url")]
	public string? RegistryUrl { get; init; }

	/// <summary>The registry type (<c>registry_type</c>).</summary>
	[JsonPropertyName("registry_type")]
	public string? RegistryType { get; init; }

	/// <summary>The registry user name (<c>user_name</c>).</summary>
	[JsonPropertyName("user_name")]
	public string? UserName { get; init; }

	/// <summary>When the scan runs (<c>schedule</c>).</summary>
	[JsonPropertyName("schedule")]
	public Schedule? Schedule { get; init; }
}
