using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.ActivityLog;

/// <summary>The user who took the action of an activity log event.</summary>
public sealed class ActivityActor
{
	/// <summary>The user's UUID (<c>id</c>); <see langword="null"/> for an anonymous action.</summary>
	[JsonPropertyName("id")]
	public string? Id { get; init; }

	/// <summary>The user's username (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }
}
