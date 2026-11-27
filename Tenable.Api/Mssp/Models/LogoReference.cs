using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>The logo an upload created or replaced.</summary>
public sealed class LogoReference
{
	/// <summary>The UUID of the logo (<c>uuid</c>).</summary>
	[JsonPropertyName("uuid")]
	public string? Uuid { get; init; }
}
