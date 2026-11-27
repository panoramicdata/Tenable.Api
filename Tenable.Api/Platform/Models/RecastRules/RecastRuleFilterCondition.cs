using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.RecastRules;

/// <summary>The operators a recast rule filter allows for one kind of finding.</summary>
public sealed class RecastRuleFilterCondition
{
	/// <summary>The condition's name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>Whether a rule must use the filter (<c>required</c>).</summary>
	[JsonPropertyName("required")]
	public bool? Required { get; init; }

	/// <summary>The operators (<c>operators</c>), such as <c>eq</c> or <c>match</c>.</summary>
	[JsonPropertyName("operators")]
	public IReadOnlyList<string> Operators { get; init; } = [];

	/// <summary>The kind of finding (<c>resource_type</c>): <c>HOST</c>, <c>HOST_AUDIT</c> or <c>WEBAPP</c>.</summary>
	[JsonPropertyName("resource_type")]
	public string? ResourceType { get; init; }
}
