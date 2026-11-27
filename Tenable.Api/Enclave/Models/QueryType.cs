using System.Text.Json.Serialization;

namespace Tenable.Api.Enclave.Models;

/// <summary>A Container Security grid that searches can query, such as <c>images</c>.</summary>
public sealed class QueryType
{
	/// <summary>The type name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }
}
