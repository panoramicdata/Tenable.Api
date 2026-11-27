using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>How the assets of an ASM subscription changed, day by day (<c>GET smartfolder/{id}/history</c>).</summary>
public sealed class SubscriptionHistory
{
	/// <summary>The days (<c>history</c>).</summary>
	[JsonPropertyName("history")]
	public IReadOnlyList<SubscriptionHistoryDay> Days { get; init; } = [];
}
