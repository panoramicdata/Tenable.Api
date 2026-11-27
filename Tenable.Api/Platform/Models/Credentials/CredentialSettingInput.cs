using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Credentials;

/// <summary>An input a credential setting's choice needs.</summary>
public sealed class CredentialSettingInput : CredentialFieldBase
{
	/// <summary>The regular expression a valid value matches (<c>regex</c>).</summary>
	[JsonPropertyName("regex")]
	public string? Regex { get; init; }

	/// <summary>A hint about the value (<c>hint</c>), such as <c>PEM formatted certificate</c>.</summary>
	[JsonPropertyName("hint")]
	public string? Hint { get; init; }

	/// <summary>A callback (<c>callback</c>); not used by managed credentials.</summary>
	[JsonPropertyName("callback")]
	public string? Callback { get; init; }

	/// <summary>How many rows a key-value input shows by default (<c>default-row-count</c>).</summary>
	[JsonPropertyName("default-row-count")]
	public int? DefaultRowCount { get; init; }

	/// <summary>Whether a key-value input hides its values (<c>hide-values</c>).</summary>
	[JsonPropertyName("hide-values")]
	public bool? HideValues { get; init; }
}
