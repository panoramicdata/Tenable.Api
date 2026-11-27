using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.AccessControl;

/// <summary>A privilege a custom role can grant, and how it relates to others (<c>GET access-control/v1/role-permissions</c>).</summary>
public sealed class RolePrivilege
{
	/// <summary>The privilege string (<c>role_permission_string</c>), such as <c>WAS.SCAN_WAS.READ</c>.</summary>
	[JsonPropertyName("role_permission_string")]
	public string? RolePermissionString { get; init; }

	/// <summary>The product domain (<c>domain</c>), such as <c>WAS</c>.</summary>
	[JsonPropertyName("domain")]
	public string? Domain { get; init; }

	/// <summary>The sub-domain (<c>sub_domain</c>), where the domain has them.</summary>
	[JsonPropertyName("sub_domain")]
	public string? SubDomain { get; init; }

	/// <summary>The entity the privilege controls (<c>entity</c>).</summary>
	[JsonPropertyName("entity")]
	public string? Entity { get; init; }

	/// <summary>The action granted (<c>action</c>), such as <c>READ</c>.</summary>
	[JsonPropertyName("action")]
	public string? Action { get; init; }

	/// <summary>The category (<c>category</c>), such as <c>WEB_APP_SCANNING</c>.</summary>
	[JsonPropertyName("category")]
	public string? Category { get; init; }

	/// <summary>The sub-category, a section of an application's user interface (<c>sub_category</c>).</summary>
	[JsonPropertyName("sub_category")]
	public string? SubCategory { get; init; }

	/// <summary>The privilege UUID (<c>uuid</c>).</summary>
	[JsonPropertyName("uuid")]
	public string? Uuid { get; init; }

	/// <summary>The display name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The privileges that holding this one also grants directly (<c>direct_children</c>).</summary>
	[JsonPropertyName("direct_children")]
	public IReadOnlyList<string> DirectChildren { get; init; } = [];

	/// <summary>The privileges that grant this one directly (<c>direct_parents</c>).</summary>
	[JsonPropertyName("direct_parents")]
	public IReadOnlyList<string> DirectParents { get; init; } = [];

	/// <summary>Every privilege that holding this one grants, directly or not (<c>included_role_permissions</c>).</summary>
	[JsonPropertyName("included_role_permissions")]
	public IReadOnlyList<string> IncludedRolePermissions { get; init; } = [];

	/// <summary>Every privilege that grants this one, directly or not (<c>including_role_permissions</c>).</summary>
	[JsonPropertyName("including_role_permissions")]
	public IReadOnlyList<string> IncludingRolePermissions { get; init; } = [];

	/// <summary>The privileges in other applications that grant the same access (<c>equivalents</c>).</summary>
	[JsonPropertyName("equivalents")]
	public IReadOnlyList<string> Equivalents { get; init; } = [];

	/// <summary>Whether this is the toggle that enables its category (<c>is_category_toggle</c>).</summary>
	[JsonPropertyName("is_category_toggle")]
	public bool? IsCategoryToggle { get; init; }

	/// <summary>Whether this is the toggle of its sub-category (<c>is_sub_category_toggle</c>).</summary>
	[JsonPropertyName("is_sub_category_toggle")]
	public bool? IsSubCategoryToggle { get; init; }

	/// <summary>Whether Tenable enables this privilege by default for its category (<c>is_category_default</c>).</summary>
	[JsonPropertyName("is_category_default")]
	public bool? IsCategoryDefault { get; init; }

	/// <summary>Whether Tenable enables this privilege by default for its sub-category (<c>is_sub_category_default</c>).</summary>
	[JsonPropertyName("is_sub_category_default")]
	public bool? IsSubCategoryDefault { get; init; }

	/// <summary>Whether the privilege is a selectable row in the user interface (<c>is_row_selectable</c>).</summary>
	[JsonPropertyName("is_row_selectable")]
	public bool? IsRowSelectable { get; init; }
}
