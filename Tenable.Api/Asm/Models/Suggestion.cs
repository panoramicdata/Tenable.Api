using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>A source ASM suggests adding to the inventory.</summary>
public sealed class Suggestion
{
	/// <summary>The suggestion ID (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public long Id { get; init; }

	/// <summary>The suggested source (<c>suggestion_text</c>).</summary>
	[JsonPropertyName("suggestion_text")]
	public string? Text { get; init; }

	/// <summary>The kind of suggestion (<c>suggestion_type</c>).</summary>
	[JsonPropertyName("suggestion_type")]
	public string? Type { get; init; }

	/// <summary>Why it was suggested (<c>suggestion_details</c>).</summary>
	[JsonPropertyName("suggestion_details")]
	public SuggestionDetails? Details { get; init; }

	/// <summary>When it was suggested (<c>created_at</c>).</summary>
	[JsonPropertyName("created_at")]
	public DateTimeOffset? CreatedAt { get; init; }

	/// <summary>When it was archived (<c>deleted_at</c>).</summary>
	[JsonPropertyName("deleted_at")]
	public DateTimeOffset? DeletedAt { get; init; }
}
