using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Credentials;

/// <summary>
/// The new values of a managed credential (<c>PUT credentials/{uuid}</c>); <see langword="null"/> properties are not sent.
/// The type cannot change.
/// </summary>
public sealed class CredentialUpdateRequest : CredentialRequestBase
{
	/// <summary>The credential name, unique in the container (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>
	/// <see langword="false"/> to turn a credential stored in a scan or policy into a managed one (<c>ad_hoc</c>); it cannot
	/// be set back to <see langword="true"/>.
	/// </summary>
	[JsonPropertyName("ad_hoc")]
	public bool? AdHoc { get; init; }

	/// <summary>The settings (<c>settings</c>), whose fields depend on the credential type.</summary>
	[JsonPropertyName("settings")]
	public JsonElement? Settings { get; init; }
}
