using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>The outcome of adding one keyword or IP range in a batch of ASM sources.</summary>
public sealed class SourceBatchResult
{
	/// <summary>The source ID (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public long? Id { get; init; }

	/// <summary>The keyword (<c>keyword</c>).</summary>
	[JsonPropertyName("keyword")]
	public string? Keyword { get; init; }

	/// <summary>Why the keyword is suspect (<c>warning</c>).</summary>
	[JsonPropertyName("warning")]
	public string? Warning { get; init; }

	/// <summary>Set when the source was already in the inventory (<c>alreadyAdded</c>).</summary>
	[JsonPropertyName("alreadyAdded")]
	public string? AlreadyAdded { get; init; }

	/// <summary>Set when the keyword holds no valid or permitted domain (<c>invalid</c>).</summary>
	[JsonPropertyName("invalid")]
	public string? Invalid { get; init; }

	/// <summary>Set when the domain is blocked (<c>blacklisted</c>).</summary>
	[JsonPropertyName("blacklisted")]
	public string? Blocked { get; init; }
}
