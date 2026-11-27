using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>One filter of the MSSP accounts list.</summary>
public sealed class AccountFilter
{
	/// <summary>The field name to use in a filter condition (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The display label (<c>readable_name</c>).</summary>
	[JsonPropertyName("readable_name")]
	public string? ReadableName { get; init; }

	/// <summary>The comparison operators the filter supports (<c>operators</c>).</summary>
	[JsonPropertyName("operators")]
	public IReadOnlyList<string> Operators { get; init; } = [];

	/// <summary>How a user interface presents the filter (<c>control</c>).</summary>
	[JsonPropertyName("control")]
	public AccountFilterControl? Control { get; init; }

	/// <summary>A legacy attribute, always null (<c>group_name</c>).</summary>
	[JsonPropertyName("group_name")]
	public string? GroupName { get; init; }
}
