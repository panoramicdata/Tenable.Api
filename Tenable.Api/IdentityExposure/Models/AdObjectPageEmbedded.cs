using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>The AD objects of a page.</summary>
public sealed class AdObjectPageEmbedded
{
	/// <summary>The AD objects (<c>ad-objects</c>).</summary>
	[JsonPropertyName("ad-objects")]
	public IReadOnlyList<AdObject> AdObjects { get; init; } = [];
}
