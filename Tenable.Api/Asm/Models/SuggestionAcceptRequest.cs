using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>Accepts ASM suggestions, adding them as sources (<c>POST suggestions/accept</c>).</summary>
public sealed class SuggestionAcceptRequest : SuggestionDecisionRequest
{
	/// <summary>The inventory to add the sources to (<c>inventory_id</c>).</summary>
	[JsonPropertyName("inventory_id")]
	public int? InventoryId { get; init; }
}
