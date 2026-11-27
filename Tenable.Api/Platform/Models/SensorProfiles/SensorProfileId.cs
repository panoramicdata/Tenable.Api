using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.SensorProfiles;

/// <summary>The UUID of a created or copied sensor profile.</summary>
public sealed class SensorProfileId
{
	/// <summary>The profile UUID (<c>uuid</c>).</summary>
	[JsonPropertyName("uuid")]
	public string? Uuid { get; init; }
}
