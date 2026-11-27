using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>A node related to an attack technique.</summary>
public sealed class AttackTechniqueNode : GraphNodeBase
{
	/// <summary>The internal ID of the node (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public string? Id { get; init; }

	/// <summary>The fully qualified name (<c>fullname</c>).</summary>
	[JsonPropertyName("fullname")]
	public string? FullName { get; init; }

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
