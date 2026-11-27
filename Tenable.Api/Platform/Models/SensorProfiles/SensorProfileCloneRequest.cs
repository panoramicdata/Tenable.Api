using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.SensorProfiles;

/// <summary>The name and description of a copy of a sensor profile (<c>POST sensors/profiles/{sensor_type}/{profile_uuid}/clone</c>).</summary>
public sealed class SensorProfileCloneRequest
{
	/// <summary>The copy's name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public required string Name { get; init; }

	/// <summary>The copy's description (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; }
}
