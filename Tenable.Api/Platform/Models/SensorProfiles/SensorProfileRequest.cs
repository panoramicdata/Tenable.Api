using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.SensorProfiles;

/// <summary>
/// A sensor profile to create (<c>POST sensors/profiles/{sensor_type}</c>) or its new values
/// (<c>PUT sensors/profiles/{sensor_type}/{profile_uuid}</c>).
/// </summary>
public sealed class SensorProfileRequest
{
	/// <summary>The profile name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public required string Name { get; init; }

	/// <summary>The description (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; }

	/// <summary>The configuration (<c>config</c>).</summary>
	[JsonPropertyName("config")]
	public SensorProfileConfig? Config { get; init; }
}
