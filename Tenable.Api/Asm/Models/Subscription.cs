using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>An ASM subscription (smart folder): a saved filter that raises alerts as matching assets appear.</summary>
public sealed class Subscription
{
	/// <summary>The subscription ID (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public int Id { get; init; }

	/// <summary>The template it was created from (<c>template_id</c>).</summary>
	[JsonPropertyName("template_id")]
	public int? TemplateId { get; init; }

	/// <summary>The name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The description (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; }

	/// <summary>The filters that select its assets (<c>filters</c>).</summary>
	[JsonPropertyName("filters")]
	public IReadOnlyList<AsmFilter> Filters { get; init; } = [];

	/// <summary>When it was last updated (<c>updated_at</c>).</summary>
	[JsonPropertyName("updated_at")]
	public DateTimeOffset? UpdatedAt { get; init; }

	/// <summary>How many assets match (<c>currentAssetCount</c>).</summary>
	[JsonPropertyName("currentAssetCount")]
	public int? CurrentAssetCount { get; init; }

	/// <summary>Where its alerts are sent (<c>notifications</c>).</summary>
	[JsonPropertyName("notifications")]
	public IReadOnlyList<SubscriptionNotification> Notifications { get; init; } = [];
}
