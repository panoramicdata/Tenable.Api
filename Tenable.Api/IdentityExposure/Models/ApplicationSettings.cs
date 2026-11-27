using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>The application settings: registration, activity logs, SMTP and defaults for new users.</summary>
public sealed class ApplicationSettings : ApplicationSettingsBase
{
	/// <summary>The IDs of the roles that new users receive by default (<c>defaultRoleIds</c>).</summary>
	[JsonPropertyName("defaultRoleIds")]
	public IReadOnlyList<int> DefaultRoleIds { get; init; } = [];
}
