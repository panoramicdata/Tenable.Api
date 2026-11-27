using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>What a scan assesses.</summary>
public sealed class WasAssessmentSettings
{
	/// <summary>Whether vulnerability assessment is enabled (<c>enable</c>).</summary>
	[JsonPropertyName("enable")]
	public bool? Enable { get; init; }

	/// <summary>The remote file used to test Remote File Inclusion (<c>rfi_remote_url</c>).</summary>
	[JsonPropertyName("rfi_remote_url")]
	public string? RfiRemoteUrl { get; init; }

	/// <summary>The dictionary for common and backup files, <c>limited</c> or <c>full</c> (<c>dictionary</c>).</summary>
	[JsonPropertyName("dictionary")]
	public string? Dictionary { get; init; }

	/// <summary>Whether fingerprinting is enabled (<c>fingerprinting</c>).</summary>
	[JsonPropertyName("fingerprinting")]
	public bool? Fingerprinting { get; init; }

	/// <summary>Whether credentials brute-forcing is enabled (<c>bruteforce</c>).</summary>
	[JsonPropertyName("bruteforce")]
	public bool? BruteForce { get; init; }

	/// <summary>Whether file upload assessment is enabled (<c>file_upload</c>).</summary>
	[JsonPropertyName("file_upload")]
	public bool? FileUpload { get; init; }

	/// <summary>Whether secrets found are validated (<c>secret_validation</c>).</summary>
	[JsonPropertyName("secret_validation")]
	public bool? SecretValidation { get; init; }

	/// <summary>Page elements the scanner must not interact with (<c>element_exclusions</c>).</summary>
	[JsonPropertyName("element_exclusions")]
	public IReadOnlyList<WasElementExclusion>? ElementExclusions { get; init; }
}
