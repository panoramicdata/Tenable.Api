using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>Changes an ASM subscription (<c>POST smartfolder/{id}/edit</c>); unset fields are unchanged.</summary>
public sealed class SubscriptionUpdateRequest
{
	/// <summary>The name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The description (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; }

	/// <summary>Where its alerts are sent (<c>notifications</c>).</summary>
	[JsonPropertyName("notifications")]
	public IReadOnlyList<SubscriptionNotification>? Notifications { get; init; }

	/// <summary>The filters that select its assets (<c>filters</c>).</summary>
	[JsonPropertyName("filters")]
	public IReadOnlyList<AsmFilter>? Filters { get; init; }

	/// <summary>Display and risk settings (<c>extra</c>).</summary>
	[JsonPropertyName("extra")]
	public SubscriptionExtra? Extra { get; init; }
}
