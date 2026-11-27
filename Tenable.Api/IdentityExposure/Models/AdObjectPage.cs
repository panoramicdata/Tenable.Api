using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>One page of AD objects (<c>GET api/ad-objects</c>), with the link to the next page.</summary>
public sealed class AdObjectPage
{
	/// <summary>The resources embedded in the response (<c>_embedded</c>).</summary>
	[JsonPropertyName("_embedded")]
	public AdObjectPageEmbedded? Embedded { get; init; }

	/// <summary>The links to further pages of results (<c>_links</c>).</summary>
	[JsonPropertyName("_links")]
	public PageLinks? Links { get; init; }
}
