using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>How many ASM suggestions were accepted or declined.</summary>
public sealed class SuggestionDecisionResult
{
	/// <summary>How many were accepted (<c>accepted</c>), when accepting.</summary>
	[JsonPropertyName("accepted")]
	public int? Accepted { get; init; }

	/// <summary>How many were declined (<c>declined</c>), when declining.</summary>
	[JsonPropertyName("declined")]
	public int? Declined { get; init; }
}
