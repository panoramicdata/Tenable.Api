using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>Changes the application settings (<c>PATCH api/application-settings</c>); <see langword="null"/> properties are left unchanged.</summary>
public sealed class ApplicationSettingsUpdateRequest : ApplicationSettingsBase
{
	/// <summary>The IDs of the roles that new users receive by default (<c>defaultRoleIds</c>).</summary>
	[JsonPropertyName("defaultRoleIds")]
	public IReadOnlyList<int>? DefaultRoleIds { get; init; }
}
