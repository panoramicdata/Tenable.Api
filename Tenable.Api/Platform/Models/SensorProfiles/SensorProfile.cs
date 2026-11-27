using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.SensorProfiles;

/// <summary>A sensor profile: the software version, plugin set and settings of the agents or scanners assigned to it.</summary>
public sealed class SensorProfile
{
	/// <summary>The profile UUID (<c>profile_uuid</c>); all zeros for the default profile.</summary>
	[JsonPropertyName("profile_uuid")]
	public string? ProfileUuid { get; init; }

	/// <summary>The profile name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The description (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; }

	/// <summary>When the profile was created (<c>created</c>).</summary>
	[JsonPropertyName("created")]
	public DateTimeOffset? Created { get; init; }

	/// <summary>When the profile was last changed (<c>updated</c>).</summary>
	[JsonPropertyName("updated")]
	public DateTimeOffset? Updated { get; init; }

	/// <summary>The configuration (<c>config</c>); empty for the default profile.</summary>
	[JsonPropertyName("config")]
	public SensorProfileConfig? Config { get; init; }
}
