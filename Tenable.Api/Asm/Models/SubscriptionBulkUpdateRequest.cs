using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>Applies the same change to several ASM subscriptions (<c>POST smartfolders/bulkedit</c>).</summary>
public sealed class SubscriptionBulkUpdateRequest
{
	/// <summary>The subscription IDs (<c>ids</c>).</summary>
	[JsonPropertyName("ids")]
	public required IReadOnlyList<int> Ids { get; init; }

	/// <summary>The change (<c>update</c>).</summary>
	[JsonPropertyName("update")]
	public required SubscriptionBulkUpdate Update { get; init; }
}
