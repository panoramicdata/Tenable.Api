using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>The query of an inventory search: a mode and text.</summary>
public sealed class InventoryQuery
{
	/// <summary><c>simple</c> (a name or ID) or <c>advanced</c> (a query string; assets only) (<c>mode</c>).</summary>
	[JsonPropertyName("mode")]
	public required string Mode { get; init; }

	/// <summary>The text to search for; may be empty (<c>text</c>).</summary>
	[JsonPropertyName("text")]
	public required string Text { get; init; }
}
