using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>One page of the deviances created or resolved since an event (<c>GET api/deviances/changed</c>).</summary>
public sealed class ChangedDeviancePage
{
	/// <summary>The resources embedded in the response (<c>_embedded</c>).</summary>
	[JsonPropertyName("_embedded")]
	public ChangedDeviancePageEmbedded? Embedded { get; init; }

	/// <summary>The links to further pages of results (<c>_links</c>).</summary>
	[JsonPropertyName("_links")]
	public PageLinks? Links { get; init; }
}
