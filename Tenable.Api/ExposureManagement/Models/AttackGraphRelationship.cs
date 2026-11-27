using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>The relationship between two nodes of an attack path.</summary>
public sealed class AttackGraphRelationship
{
	/// <summary>The ID of the relationship (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public long? Id { get; init; }

	/// <summary>The ID of the starting node (<c>start</c>).</summary>
	[JsonPropertyName("start")]
	public long? Start { get; init; }

	/// <summary>The ID of the ending node (<c>end</c>).</summary>
	[JsonPropertyName("end")]
	public long? End { get; init; }

	/// <summary>The type of relationship (<c>type</c>).</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>The properties of the relationship (<c>properties</c>).</summary>
	[JsonPropertyName("properties")]
	public JsonElement? Properties { get; init; }
}
