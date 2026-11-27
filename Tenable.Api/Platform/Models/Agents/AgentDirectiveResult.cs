using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Agents;

/// <summary>An instruction created for one agent (<c>POST scanners/null/agents/{agent_id}/directives</c>).</summary>
public sealed class AgentDirectiveResult
{
	/// <summary>The instruction UUID (<c>uuid</c>).</summary>
	[JsonPropertyName("uuid")]
	public string? Uuid { get; init; }

	/// <summary>The instruction UUID again (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public string? Id { get; init; }

	/// <summary>The UUID of the agent's container (<c>container_uuid</c>).</summary>
	[JsonPropertyName("container_uuid")]
	public string? ContainerUuid { get; init; }

	/// <summary>The UUID of the agent the instruction was sent to (<c>sensor_uuid</c>).</summary>
	[JsonPropertyName("sensor_uuid")]
	public string? SensorUuid { get; init; }

	/// <summary>The UUID of the user who created the instruction (<c>owner_uuid</c>).</summary>
	[JsonPropertyName("owner_uuid")]
	public string? OwnerUuid { get; init; }

	/// <summary>The kind of instruction (<c>type</c>), such as <c>restart</c>.</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>The instruction's status (<c>status</c>), such as <c>pending</c>.</summary>
	[JsonPropertyName("status")]
	public string? Status { get; init; }

	/// <summary>The options sent with the instruction (<c>options</c>), as given.</summary>
	[JsonPropertyName("options")]
	public JsonElement? Options { get; init; }

	/// <summary>When the instruction was created, in Unix milliseconds (<c>created</c>).</summary>
	[JsonPropertyName("created")]
	public long? Created { get; init; }

	/// <summary>When the instruction was last changed, in Unix milliseconds (<c>modified</c>).</summary>
	[JsonPropertyName("modified")]
	public long? Modified { get; init; }

	/// <summary>How many seconds the instruction lives (<c>ttl</c>).</summary>
	[JsonPropertyName("ttl")]
	public int? Ttl { get; init; }

	/// <summary>The size of the instruction's stored results (<c>results_blob_size</c>).</summary>
	[JsonPropertyName("results_blob_size")]
	public long? ResultsBlobSize { get; init; }
}
