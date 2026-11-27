using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>An attack technique on an attack path.</summary>
public sealed class AttackPathTechnique
{
	/// <summary>The internal ID of the technique node (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public long? Id { get; init; }

	/// <summary>The name of the technique (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The fully qualified name (<c>full_name</c>).</summary>
	[JsonPropertyName("full_name")]
	public string? FullName { get; init; }

	/// <summary>The name of the attack technique (<c>technique</c>).</summary>
	[JsonPropertyName("technique")]
	public string? Technique { get; init; }

	/// <summary>The external ID (<c>external_id</c>).</summary>
	[JsonPropertyName("external_id")]
	public string? ExternalId { get; init; }

	/// <summary>The target of the technique (<c>target</c>).</summary>
	[JsonPropertyName("target")]
	public string? Target { get; init; }

	/// <summary>The UUID of the asset the technique applies to, or an empty string (<c>asset_id</c>).</summary>
	[JsonPropertyName("asset_id")]
	public string? AssetId { get; init; }

	/// <summary>The UUID of the procedure the technique corresponds to (<c>procedure_uuid</c>).</summary>
	[JsonPropertyName("procedure_uuid")]
	public string? ProcedureUuid { get; init; }

	/// <summary>The weight the attack path algorithm gives the technique (<c>apa_weight</c>).</summary>
	[JsonPropertyName("apa_weight")]
	public double? ApaWeight { get; init; }

	/// <summary>Information about the technique's sources (<c>source_information</c>).</summary>
	[JsonPropertyName("source_information")]
	public string? SourceInformation { get; init; }

	/// <summary>The graph labels (<c>labels</c>).</summary>
	[JsonPropertyName("labels")]
	public IReadOnlyList<string> Labels { get; init; } = [];

	/// <summary>The IDs of the nodes the technique links (<c>nodes</c>).</summary>
	[JsonPropertyName("nodes")]
	public IReadOnlyList<long> Nodes { get; init; } = [];

	/// <summary>The IDs of the weaknesses the technique exploits (<c>weaknessesIds</c>).</summary>
	[JsonPropertyName("weaknessesIds")]
	public IReadOnlyList<string> WeaknessIds { get; init; } = [];

	/// <summary>The procedure used (<c>method</c>).</summary>
	[JsonPropertyName("method")]
	public AttackProcedure? Method { get; init; }

	/// <summary>The mitigations that apply to the technique (<c>mitigations</c>).</summary>
	[JsonPropertyName("mitigations")]
	public IReadOnlyList<JsonElement> Mitigations { get; init; } = [];
}
