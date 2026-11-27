using System.Text.Json.Serialization;

namespace Tenable.Api.Enclave.Models;

/// <summary>How many Container Security results match a search (<c>POST .../search/count</c>).</summary>
public sealed class CountResult
{
	/// <summary>The number of matches (<c>total</c>).</summary>
	[JsonPropertyName("total")]
	public long? Total { get; init; }
}
