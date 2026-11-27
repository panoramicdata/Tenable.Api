using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.ActivityLog;

/// <summary>One key and value of an activity log event's details.</summary>
public sealed class ActivityField
{
	/// <summary>The key (<c>key</c>), such as <c>X-Forwarded-For</c>.</summary>
	[JsonPropertyName("key")]
	public string? Key { get; init; }

	/// <summary>The value (<c>value</c>).</summary>
	[JsonPropertyName("value")]
	public string? Value { get; init; }
}
