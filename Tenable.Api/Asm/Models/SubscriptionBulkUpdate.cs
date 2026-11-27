using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>The change applied to every subscription of a bulk edit.</summary>
public sealed class SubscriptionBulkUpdate
{
	/// <summary>Where their alerts are sent (<c>notifications</c>).</summary>
	[JsonPropertyName("notifications")]
	public IReadOnlyList<SubscriptionNotification>? Notifications { get; init; }
}
