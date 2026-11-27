using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>A node of an attack path, as listed with the path.</summary>
public sealed class AttackPathNode : GraphNodeBase
{
	/// <summary>The internal ID of the node (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public long? Id { get; init; }

	/// <summary>The fully qualified name (<c>full_name</c>).</summary>
	[JsonPropertyName("full_name")]
	public string? FullName { get; init; }

	/// <summary>The mitigations that apply to the node (<c>mitigations</c>).</summary>
	[JsonPropertyName("mitigations")]
	public IReadOnlyList<JsonElement> Mitigations { get; init; } = [];
}
