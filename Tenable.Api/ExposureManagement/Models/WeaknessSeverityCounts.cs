using System.Text.Json.Serialization;
using Tenable.Api.Models;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>The number of weaknesses at each severity.</summary>
public sealed class WeaknessSeverityCounts : SeverityLevelsBase
{
	/// <summary>Every severity (<c>total</c>).</summary>
	[JsonPropertyName("total")]
	public int? Total { get; init; }
}
