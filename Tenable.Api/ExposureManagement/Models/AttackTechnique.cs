using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>A top attack technique in your organization.</summary>
public sealed class AttackTechnique
{
	/// <summary>The serial ID (<c>serial_id</c>).</summary>
	[JsonPropertyName("serial_id")]
	public long? SerialId { get; init; }

	/// <summary>The MITRE ATT&amp;CK technique ID, such as <c>T1021.001</c> (<c>mitre_id</c>).</summary>
	[JsonPropertyName("mitre_id")]
	public string? MitreId { get; init; }

	/// <summary>The name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The name with its graph node ID (<c>technique_name</c>).</summary>
	[JsonPropertyName("technique_name")]
	public string? TechniqueName { get; init; }

	/// <summary>The priority: <c>low</c>, <c>medium</c>, <c>high</c> or <c>critical</c> (<c>priority</c>).</summary>
	[JsonPropertyName("priority")]
	public string? Priority { get; init; }

	/// <summary>The state, <c>open</c> or <c>archive</c> (<c>state</c>).</summary>
	[JsonPropertyName("state")]
	public string? State { get; init; }

	/// <summary>The status, such as <c>to_do</c> (<c>status</c>).</summary>
	[JsonPropertyName("status")]
	public string? Status { get; init; }

	/// <summary>When the technique was created (<c>created</c>).</summary>
	[JsonPropertyName("created")]
	public DateTimeOffset? Created { get; init; }

	/// <summary>When the technique was last updated (<c>last_updated_at</c>).</summary>
	[JsonPropertyName("last_updated_at")]
	public DateTimeOffset? LastUpdatedAt { get; init; }

	/// <summary>The number of attack paths using the technique that you can see (<c>vector_count</c>).</summary>
	[JsonPropertyName("vector_count")]
	public int? VectorCount { get; init; }

	/// <summary>The total number of attack paths using the technique (<c>total_vector_count</c>).</summary>
	[JsonPropertyName("total_vector_count")]
	public int? TotalVectorCount { get; init; }

	/// <summary>The number of critical assets affected that you can see (<c>critical_assets_count</c>).</summary>
	[JsonPropertyName("critical_assets_count")]
	public int? CriticalAssetsCount { get; init; }

	/// <summary>The total number of critical assets affected (<c>total_critical_assets_count</c>).</summary>
	[JsonPropertyName("total_critical_assets_count")]
	public int? TotalCriticalAssetsCount { get; init; }

	/// <summary>The MITRE ATT&amp;CK tactics (<c>tactics</c>).</summary>
	[JsonPropertyName("tactics")]
	public IReadOnlyList<string> Tactics { get; init; } = [];

	/// <summary>The associated tools (<c>tools</c>).</summary>
	[JsonPropertyName("tools")]
	public IReadOnlyList<string> Tools { get; init; } = [];

	/// <summary>The associated malware (<c>malwares</c>).</summary>
	[JsonPropertyName("malwares")]
	public IReadOnlyList<string> Malwares { get; init; } = [];

	/// <summary>The mitigations (<c>mitigations</c>).</summary>
	[JsonPropertyName("mitigations")]
	public IReadOnlyList<string> Mitigations { get; init; } = [];

	/// <summary>The threat actor groups known to use the technique (<c>groups</c>).</summary>
	[JsonPropertyName("groups")]
	public IReadOnlyList<string> Groups { get; init; } = [];

	/// <summary>The UUIDs of the affected assets (<c>assets_ids</c>).</summary>
	[JsonPropertyName("assets_ids")]
	public IReadOnlyList<string> AssetIds { get; init; } = [];

	/// <summary>The detections that evidence the technique, such as <c>NESSUS:71246</c> (<c>detection_ids</c>).</summary>
	[JsonPropertyName("detection_ids")]
	public IReadOnlyList<string> DetectionIds { get; init; } = [];

	/// <summary>The weaknesses exploited, such as CVEs (<c>weaknesses_ids</c>).</summary>
	[JsonPropertyName("weaknesses_ids")]
	public IReadOnlyList<string> WeaknessIds { get; init; } = [];

	/// <summary>The detections that contributed evidence (<c>source_information</c>).</summary>
	[JsonPropertyName("source_information")]
	public IReadOnlyList<AttackTechniqueSource> SourceInformation { get; init; } = [];

	/// <summary>The attack graph nodes related to the technique (<c>related_nodes</c>).</summary>
	[JsonPropertyName("related_nodes")]
	public AttackTechniqueRelatedNodes? RelatedNodes { get; init; }
}
