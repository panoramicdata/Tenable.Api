using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>A node related to an attack technique.</summary>
public sealed class AttackTechniqueNode
{
	/// <summary>The internal ID of the node (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public string? Id { get; init; }

	/// <summary>The display name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The fully qualified name (<c>fullname</c>).</summary>
	[JsonPropertyName("fullname")]
	public string? FullName { get; init; }

	/// <summary>The UUID of the asset, if the node is one (<c>asset_id</c>).</summary>
	[JsonPropertyName("asset_id")]
	public string? AssetId { get; init; }

	/// <summary>The graph labels (<c>labels</c>).</summary>
	[JsonPropertyName("labels")]
	public IReadOnlyList<string> Labels { get; init; } = [];

	/// <summary>The data sources, such as <c>T.IO</c> (<c>sources</c>).</summary>
	[JsonPropertyName("sources")]
	public IReadOnlyList<string> Sources { get; init; } = [];

	/// <summary>Whether the node is a crown jewel (<c>isCrownJewel</c>).</summary>
	[JsonPropertyName("isCrownJewel")]
	public bool? IsCrownJewel { get; init; }

	/// <summary>Whether access control restricts your view of the node (<c>rbac_restricted</c>).</summary>
	[JsonPropertyName("rbac_restricted")]
	public bool? RbacRestricted { get; init; }

	/// <summary>The vulnerability the node represents, such as a CVE (<c>vulnerability_id</c>).</summary>
	[JsonPropertyName("vulnerability_id")]
	public string? VulnerabilityId { get; init; }
}
