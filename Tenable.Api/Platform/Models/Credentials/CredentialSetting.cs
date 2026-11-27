using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Credentials;

/// <summary>One setting a credential type takes.</summary>
public sealed class CredentialSetting : CredentialFieldBase
{
	/// <summary>The choices of a select setting (<c>options</c>).</summary>
	[JsonPropertyName("options")]
	public IReadOnlyList<CredentialSettingOption> Options { get; init; } = [];

	/// <summary>The choice selected by default (<c>default</c>).</summary>
	[JsonPropertyName("default")]
	public string? Default { get; init; }

	/// <summary>Alternative IDs (<c>alt_ids</c>); not used by managed credentials.</summary>
	[JsonPropertyName("alt_ids")]
	public string? AltIds { get; init; }

	/// <summary>Preferences (<c>preferences</c>); not used by managed credentials.</summary>
	[JsonPropertyName("preferences")]
	public IReadOnlyList<string> Preferences { get; init; } = [];
}
