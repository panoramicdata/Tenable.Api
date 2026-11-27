using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.ActivityLog;

/// <summary>The entity an activity log event acted on.</summary>
public sealed class ActivityTarget
{
	/// <summary>The entity's ID (<c>id</c>), such as a user UUID.</summary>
	[JsonPropertyName("id")]
	public string? Id { get; init; }

	/// <summary>The entity's name (<c>name</c>), such as a username.</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The entity type (<c>type</c>), such as <c>User</c> or <c>Session</c>.</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }
}
