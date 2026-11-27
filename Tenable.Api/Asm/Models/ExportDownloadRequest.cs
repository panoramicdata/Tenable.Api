using Refit;
using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>The form that downloads an ASM export (<c>POST export/download</c>).</summary>
public sealed class ExportDownloadRequest
{
	/// <summary>The token an export request returned (<c>token</c>).</summary>
	[JsonPropertyName("token")]
	[AliasAs("token")]
	public required string Token { get; init; }
}
