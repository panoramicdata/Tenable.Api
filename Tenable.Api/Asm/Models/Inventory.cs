using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>An ASM inventory.</summary>
public sealed class Inventory
{
	/// <summary>The inventory ID (<c>inventory_id</c>).</summary>
	[JsonPropertyName("inventory_id")]
	public int Id { get; init; }

	/// <summary>The inventory name (<c>inventory_name</c>).</summary>
	[JsonPropertyName("inventory_name")]
	public string? Name { get; init; }

	/// <summary>The description (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; }

	/// <summary>Notes (<c>notes</c>).</summary>
	[JsonPropertyName("notes")]
	public string? Notes { get; init; }

	/// <summary>How many assets it has (<c>current_asset_count</c>).</summary>
	[JsonPropertyName("current_asset_count")]
	public int? CurrentAssetCount { get; init; }

	/// <summary>1 when source suggestions are enabled (<c>source_suggestions</c>).</summary>
	[JsonPropertyName("source_suggestions")]
	public int? SourceSuggestions { get; init; }

	/// <summary>How many suggestions it has (<c>suggestions_count</c>).</summary>
	[JsonPropertyName("suggestions_count")]
	public int? SuggestionsCount { get; init; }

	/// <summary>The business ID (<c>business_id</c>).</summary>
	[JsonPropertyName("business_id")]
	public long? BusinessId { get; init; }

	/// <summary>The inventory's API key (<c>api_key</c>); treat it as a secret.</summary>
	[JsonPropertyName("api_key")]
	public string? ApiKey { get; init; }

	/// <summary>The subdomain enumeration wordlist (<c>enumeration_wordlist</c>), such as <c>custom</c>.</summary>
	[JsonPropertyName("enumeration_wordlist")]
	public string? EnumerationWordlist { get; init; }

	/// <summary>Whether a custom wordlist was uploaded (<c>has_custom_wordlist</c>).</summary>
	[JsonPropertyName("has_custom_wordlist")]
	public bool? HasCustomWordlist { get; init; }

	/// <summary>How many users it has (<c>users_total</c>).</summary>
	[JsonPropertyName("users_total")]
	public int? UsersTotal { get; init; }

	/// <summary>Over how many days the asset refresh cycle is spread (<c>app_refresh_rate_days</c>).</summary>
	[JsonPropertyName("app_refresh_rate_days")]
	public int? AppRefreshRateDays { get; init; }

	/// <summary>The linked Tenable container ID (<c>ext_container_id</c>).</summary>
	[JsonPropertyName("ext_container_id")]
	public string? ExternalContainerId { get; init; }

	/// <summary>Whether the HTML custom column is enabled (<c>html_custom_column_enabled</c>).</summary>
	[JsonPropertyName("html_custom_column_enabled")]
	public bool? HtmlCustomColumnEnabled { get; init; }

	/// <summary>Whether it is the user's default inventory (<c>is_default</c>).</summary>
	[JsonPropertyName("is_default")]
	public bool? IsDefault { get; init; }
}
