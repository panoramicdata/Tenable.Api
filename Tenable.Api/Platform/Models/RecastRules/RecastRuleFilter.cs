using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.RecastRules;

/// <summary>A property recast rules can filter findings on.</summary>
public sealed class RecastRuleFilter
{
	/// <summary>The filter's name (<c>name</c>), such as <c>DEFINITION_ID</c>.</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The property to use in a <see cref="Queries.Condition"/> (<c>search_value</c>), such as <c>definition.id</c>.</summary>
	[JsonPropertyName("search_value")]
	public string? SearchValue { get; init; }

	/// <summary>
	/// What the property belongs to (<c>property_target</c>): <c>CUSTOM_TARGETS</c>, <c>FINDINGS</c> or <c>COMPLIANCE_SCANS</c>.
	/// </summary>
	[JsonPropertyName("property_target")]
	public string? PropertyTarget { get; init; }

	/// <summary>The operators allowed, by kind of finding (<c>conditions</c>).</summary>
	[JsonPropertyName("conditions")]
	public IReadOnlyList<RecastRuleFilterCondition> Conditions { get; init; } = [];

	/// <summary>Whether the property can only be searched, not used in a rule (<c>search_only</c>).</summary>
	[JsonPropertyName("search_only")]
	public bool? SearchOnly { get; init; }

	/// <summary>The same as <see cref="SearchOnly"/>, which the definition also documents as <c>searchOnly</c>.</summary>
	[JsonPropertyName("searchOnly")]
	public bool? SearchOnlyCamelCase { get; init; }
}
