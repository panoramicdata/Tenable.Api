using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>The deviances of a page.</summary>
public sealed class ChangedDeviancePageEmbedded
{
	/// <summary>The deviances that were created or resolved (<c>deviance</c>).</summary>
	[JsonPropertyName("deviance")]
	public IReadOnlyList<Deviance> Deviances { get; init; } = [];
}
