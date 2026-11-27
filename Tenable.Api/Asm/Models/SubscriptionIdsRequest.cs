using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>Selects ASM subscriptions by ID (<c>POST smartfolders/bulkdelete</c>).</summary>
public sealed class SubscriptionIdsRequest
{
	/// <summary>The subscription IDs (<c>ids</c>).</summary>
	[JsonPropertyName("ids")]
	public required IReadOnlyList<int> Ids { get; init; }
}
