using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>The fields every node of the exposure graph shares, whether listed with an attack path or a technique.</summary>
public abstract class GraphNodeBase
{
	/// <summary>The display name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The UUID of the asset, if the node is one; otherwise empty or absent (<c>asset_id</c>).</summary>
	[JsonPropertyName("asset_id")]
	public string? AssetId { get; init; }

	/// <summary>The graph labels, such as <c>Asset</c> (<c>labels</c>).</summary>
	[JsonPropertyName("labels")]
	public IReadOnlyList<string> Labels { get; init; } = [];
}
