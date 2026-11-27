using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>The links of a page of results.</summary>
public sealed class PageLinks
{
	/// <summary>The absolute URL of the next page of results (<c>next</c>).</summary>
	[JsonPropertyName("next")]
	public string? Next { get; init; }
}
