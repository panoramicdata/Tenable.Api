using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>One user action recorded by ASM.</summary>
public sealed class UserActionLog
{
	/// <summary>The log item ID (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public Guid Id { get; init; }

	/// <summary>The action (<c>action</c>).</summary>
	[JsonPropertyName("action")]
	public string? Action { get; init; }

	/// <summary>What the action applied to (<c>target</c>).</summary>
	[JsonPropertyName("target")]
	public string? Target { get; init; }

	/// <summary>The user who acted (<c>actor</c>).</summary>
	[JsonPropertyName("actor")]
	public string? Actor { get; init; }

	/// <summary>The ID of the user who acted (<c>actor_id</c>).</summary>
	[JsonPropertyName("actor_id")]
	public int? ActorId { get; init; }

	/// <summary>The inventory (<c>inventory_id</c>).</summary>
	[JsonPropertyName("inventory_id")]
	public int? InventoryId { get; init; }

	/// <summary>Values that describe the action (<c>description_values</c>).</summary>
	[JsonPropertyName("description_values")]
	public string? DescriptionValues { get; init; }

	/// <summary>When it happened (<c>created_at</c>).</summary>
	[JsonPropertyName("created_at")]
	public DateTimeOffset? CreatedAt { get; init; }
}
