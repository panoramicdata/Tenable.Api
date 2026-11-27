using System.Text.Json.Serialization;

namespace Tenable.Api.Enclave.Models;

/// <summary>A Container Security query name that stands for several properties.</summary>
public sealed class QueryAlias
{
	/// <summary>The alias (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The properties it stands for (<c>properties</c>).</summary>
	[JsonPropertyName("properties")]
	public IReadOnlyList<string> Properties { get; init; } = [];
}
