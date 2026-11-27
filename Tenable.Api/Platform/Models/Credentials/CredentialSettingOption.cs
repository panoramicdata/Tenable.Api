using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Credentials;

/// <summary>One choice of a credential type's select setting, such as an authentication method.</summary>
public sealed class CredentialSettingOption
{
	/// <summary>The choice's system name (<c>id</c>), such as <c>Password</c>.</summary>
	[JsonPropertyName("id")]
	public string? Id { get; init; }

	/// <summary>The choice's display name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The further inputs the choice needs (<c>inputs</c>); empty when none.</summary>
	[JsonPropertyName("inputs")]
	public IReadOnlyList<CredentialSettingInput> Inputs { get; init; } = [];
}
