using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>Whether an ASM key update or deletion succeeded.</summary>
public sealed class SuccessResult
{
	/// <summary>Whether it succeeded (<c>success</c>).</summary>
	[JsonPropertyName("success")]
	public bool? Success { get; init; }
}
