using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.SensorProfiles;

/// <summary>The sensor profiles of one sensor type.</summary>
public sealed class SensorProfileList
{
	/// <summary>The profiles (<c>profiles</c>).</summary>
	[JsonPropertyName("profiles")]
	public IReadOnlyList<SensorProfile> Profiles { get; init; } = [];
}
