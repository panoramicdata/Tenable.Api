using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>A subscription alert: new assets found by a subscription (smart folder) on a day.</summary>
public sealed class Alert
{
	/// <summary>The alert ID (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public int Id { get; init; }

	/// <summary>The subscription (smart folder) ID (<c>smart_folder_id</c>).</summary>
	[JsonPropertyName("smart_folder_id")]
	public int? SmartFolderId { get; init; }

	/// <summary>How many new assets were found (<c>new_assets</c>).</summary>
	[JsonPropertyName("new_assets")]
	public int? NewAssets { get; init; }

	/// <summary>When the alert was raised (<c>date</c>).</summary>
	[JsonPropertyName("date")]
	public DateTimeOffset? Date { get; init; }
}
