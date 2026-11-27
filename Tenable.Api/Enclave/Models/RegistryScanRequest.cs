using System.Text.Json.Serialization;

namespace Tenable.Api.Enclave.Models;

/// <summary>
/// A Container Security registry scan to create or replace (<c>POST public/consec/api/v1/scans</c>,
/// <c>PUT public/consec/api/v1/scans/{id}</c>).
/// </summary>
public sealed class RegistryScanRequest
{
	/// <summary>The scan ID (<c>id</c>); leave it <see langword="null"/> when creating.</summary>
	[JsonPropertyName("id")]
	public Guid? Id { get; init; }

	/// <summary>The scanner that runs the scan (<c>scanner_id</c>).</summary>
	[JsonPropertyName("scanner_id")]
	public required Guid ScannerId { get; init; }

	/// <summary>The scan name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public required string Name { get; init; }

	/// <summary>The registry URL (<c>registry_url</c>).</summary>
	[JsonPropertyName("registry_url")]
	public required string RegistryUrl { get; init; }

	/// <summary>The registry type (<c>registry_type</c>), such as <c>HARBOR</c>.</summary>
	[JsonPropertyName("registry_type")]
	public required string RegistryType { get; init; }

	/// <summary>The registry user name (<c>user_name</c>).</summary>
	[JsonPropertyName("user_name")]
	public string? UserName { get; init; }

	/// <summary>The registry password (<c>password</c>). Never logged by this library.</summary>
	[JsonPropertyName("password")]
	public string? Password { get; init; }

	/// <summary>When the scan runs (<c>schedule</c>).</summary>
	[JsonPropertyName("schedule")]
	public Schedule? Schedule { get; init; }
}
