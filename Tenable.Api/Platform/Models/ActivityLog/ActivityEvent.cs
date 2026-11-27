using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.ActivityLog;

/// <summary>One activity log event: an action a user took, successful or not.</summary>
public sealed class ActivityEvent
{
	/// <summary>The event ID (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public string? Id { get; init; }

	/// <summary>The action taken (<c>action</c>), such as <c>session.create</c> or <c>user.authenticate.password</c>.</summary>
	[JsonPropertyName("action")]
	public string? Action { get; init; }

	/// <summary>Whether the action created (<c>c</c>), read (<c>r</c>), updated (<c>u</c>) or deleted (<c>d</c>) an entity (<c>crud</c>).</summary>
	[JsonPropertyName("crud")]
	public string? Crud { get; init; }

	/// <summary>Whether the action failed (<c>is_failure</c>).</summary>
	[JsonPropertyName("is_failure")]
	public bool? IsFailure { get; init; }

	/// <summary>When the event occurred (<c>received</c>).</summary>
	[JsonPropertyName("received")]
	public DateTimeOffset? Received { get; init; }

	/// <summary>A description of the event (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; }

	/// <summary>The user who took the action (<c>actor</c>).</summary>
	[JsonPropertyName("actor")]
	public ActivityActor? Actor { get; init; }

	/// <summary>Whether the action was anonymous (<c>is_anonymous</c>).</summary>
	[JsonPropertyName("is_anonymous")]
	public bool? IsAnonymous { get; init; }

	/// <summary>The entity acted on (<c>target</c>).</summary>
	[JsonPropertyName("target")]
	public ActivityTarget? Target { get; init; }

	/// <summary>Further details as keys and values, which vary by action (<c>fields</c>).</summary>
	[JsonPropertyName("fields")]
	public IReadOnlyList<ActivityField> Fields { get; init; } = [];
}
