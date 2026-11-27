using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>The status an ASM bulk operation returns.</summary>
public sealed class StatusResult
{
	/// <summary>The status (<c>status</c>), such as <c>ok</c>.</summary>
	[JsonPropertyName("status")]
	public string? Status { get; init; }
}
