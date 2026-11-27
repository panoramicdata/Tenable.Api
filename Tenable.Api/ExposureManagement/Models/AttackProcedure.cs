using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>The procedure an attack technique uses.</summary>
public sealed class AttackProcedure
{
	/// <summary>The internal ID of the procedure node (<c>_id</c>).</summary>
	[JsonPropertyName("_id")]
	public long? Id { get; init; }

	/// <summary>The UUID of the procedure (<c>uuid</c>).</summary>
	[JsonPropertyName("uuid")]
	public string? Uuid { get; init; }

	/// <summary>The name of the procedure (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The status, such as <c>to_do</c> (<c>status</c>).</summary>
	[JsonPropertyName("status")]
	public string? Status { get; init; }

	/// <summary>The state, <c>open</c> or <c>archive</c> (<c>state</c>).</summary>
	[JsonPropertyName("state")]
	public string? State { get; init; }

	/// <summary>The number of attack vectors using the procedure (<c>vector_count</c>).</summary>
	[JsonPropertyName("vector_count")]
	public int? VectorCount { get; init; }

	/// <summary>The priority score (<c>priority_score</c>).</summary>
	[JsonPropertyName("priority_score")]
	public double? PriorityScore { get; init; }

	/// <summary>Information about the procedure's sources (<c>source_information</c>).</summary>
	[JsonPropertyName("source_information")]
	public string? SourceInformation { get; init; }

	/// <summary>The procedure's metadata (<c>metadata</c>).</summary>
	[JsonPropertyName("metadata")]
	public JsonElement? Metadata { get; init; }

	/// <summary>When the procedure was last updated (<c>_updated</c>).</summary>
	[JsonPropertyName("_updated")]
	public DateTimeOffset? Updated { get; init; }
}
