using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>The token of an ASM export, to pass to <c>POST export/download</c>.</summary>
public sealed class ExportToken
{
	/// <summary>The export token (<c>token</c>).</summary>
	[JsonPropertyName("token")]
	public string? Token { get; init; }
}
