using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>The logos uploaded to the MSSP Portal.</summary>
public sealed class LogoList
{
	/// <summary>The logos (<c>logos</c>).</summary>
	[JsonPropertyName("logos")]
	public IReadOnlyList<Logo> Logos { get; init; } = [];
}
