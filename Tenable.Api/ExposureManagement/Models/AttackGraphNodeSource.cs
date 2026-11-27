using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>A source of an attack path node.</summary>
public sealed class AttackGraphNodeSource
{
	/// <summary>The ID of the source (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public string? Id { get; init; }

	/// <summary>The name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The full name (<c>fullname</c>).</summary>
	[JsonPropertyName("fullname")]
	public string? FullName { get; init; }

	/// <summary>The graph labels (<c>labels</c>).</summary>
	[JsonPropertyName("labels")]
	public IReadOnlyList<string> Labels { get; init; } = [];

	/// <summary>Whether the node is a crown jewel (<c>isCrownJewel</c>).</summary>
	[JsonPropertyName("isCrownJewel")]
	public bool? IsCrownJewel { get; init; }

	/// <summary>The vulnerability the source represents (<c>vulnerability_id</c>).</summary>
	[JsonPropertyName("vulnerability_id")]
	public string? VulnerabilityId { get; init; }

	/// <summary>The ID of the asset (<c>asset_id</c>).</summary>
	[JsonPropertyName("asset_id")]
	public string? AssetId { get; init; }
}
