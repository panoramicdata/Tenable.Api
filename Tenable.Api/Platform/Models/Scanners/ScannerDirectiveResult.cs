using System.Text.Json.Serialization;
using Tenable.Api.Platform.Models.Directives;

namespace Tenable.Api.Platform.Models.Scanners;

/// <summary>A directive queued for a scanner.</summary>
public sealed class ScannerDirectiveResult : DirectiveResultBase
{
	/// <summary>The directive's options (<c>options</c>).</summary>
	[JsonPropertyName("options")]
	public ScannerDirectiveOptions? Options { get; init; }
}
