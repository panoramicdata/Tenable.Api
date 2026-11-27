using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>A trust relationship between two domains.</summary>
public sealed class TopologyTrust
{
	/// <summary>The topology identifier of the trusting domain (<c>from</c>).</summary>
	[JsonPropertyName("from")]
	public string? From { get; init; }

	/// <summary>The topology identifier of the trusted domain (<c>to</c>).</summary>
	[JsonPropertyName("to")]
	public string? To { get; init; }

	/// <summary>The hazard level of the trust relationship (<c>hazardLevel</c>).</summary>
	[JsonPropertyName("hazardLevel")]
	public string? HazardLevel { get; init; }

	/// <summary>The attributes of the trust relationship, such as <c>WITHIN_FOREST</c> or <c>FOREST_TRANSITIVE</c> (<c>attributes</c>).</summary>
	[JsonPropertyName("attributes")]
	public IReadOnlyList<string> Attributes { get; init; } = [];
}
