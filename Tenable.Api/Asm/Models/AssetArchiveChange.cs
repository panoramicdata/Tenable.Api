using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>Archives or unarchives one ASM asset (an item of <c>POST asset/hide</c>).</summary>
public sealed class AssetArchiveChange
{
	/// <summary>The asset ID (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public required string Id { get; init; }

	/// <summary><see langword="true"/> to archive the asset, <see langword="false"/> to unarchive it (<c>hidden</c>).</summary>
	[JsonPropertyName("hidden")]
	public required bool Archive { get; init; }
}
