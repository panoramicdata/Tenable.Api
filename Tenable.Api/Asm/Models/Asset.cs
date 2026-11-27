using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>
/// One ASM asset: a hostname or IP address with everything ASM discovered about it. Properties are flat, named by their
/// dotted column (such as <c>bd.ip_address</c>), and only the columns requested come back.
/// </summary>
/// <remarks>
/// The deprecated <c>bd.hostname</c> is not modelled (use <see cref="RecordValue"/>). Values of custom columns
/// (<c>bd.tag_&lt;tag_id&gt;_&lt;type&gt;</c>) and columns this library does not model are in <see cref="AdditionalProperties"/>.
/// </remarks>
public sealed partial class Asset
{
	/// <summary>When each data namespace of the asset was last queued for update (<c>app_updates</c>).</summary>
	[JsonPropertyName("app_updates")]
	public AssetAppUpdates? AppUpdates { get; init; }

	/// <summary>When the asset was added to the current inventory, in epoch milliseconds (<c>bd.addedtoportfolio</c>).</summary>
	[JsonPropertyName("bd.addedtoportfolio")]
	public long? AddedToInventory { get; init; }

	/// <summary>Domain name of Asset (<c>bd.domain</c>).</summary>
	[JsonPropertyName("bd.domain")]
	public string? Domain { get; init; }

	/// <summary>IP address of the Asset (<c>bd.ip_address</c>).</summary>
	[JsonPropertyName("bd.ip_address")]
	public string? IpAddress { get; init; }

	/// <summary>Hostname of the Asset in case of CNAME records (<c>bd.original_hostname</c>).</summary>
	[JsonPropertyName("bd.original_hostname")]
	public string? OriginalHostname { get; init; }

	/// <summary>DNS record type of Asset (<c>bd.record_type</c>).</summary>
	[JsonPropertyName("bd.record_type")]
	public string? RecordType { get; init; }

	/// <summary>DNS record value of Asset (<c>bd.record_value</c>).</summary>
	[JsonPropertyName("bd.record_value")]
	public string? RecordValue { get; init; }

	/// <summary>Whether the hostname of the Asset is a subdomain or not (<c>bd.subdomain</c>).</summary>
	[JsonPropertyName("bd.subdomain")]
	public bool? IsSubdomain { get; init; }

	/// <summary>IDs of simple Tags associated with the Asset. Corresponds with the Tag column on the UI (<c>bd.tags</c>).</summary>
	[JsonPropertyName("bd.tags")]
	public IReadOnlyList<int> TagIds { get; init; } = [];

	/// <summary>The text custom columns of the asset (<c>bd.string_custom_columns</c>).</summary>
	[JsonPropertyName("bd.string_custom_columns")]
	public IReadOnlyList<JsonElement> StringCustomColumns { get; init; } = [];

	/// <summary>The number custom columns of the asset (<c>bd.custom_columns</c>).</summary>
	[JsonPropertyName("bd.custom_columns")]
	public IReadOnlyList<JsonElement> CustomColumns { get; init; } = [];

	/// <summary>The list of source ids that the asset belongs to (<c>bd.sources</c>).</summary>
	[JsonPropertyName("bd.sources")]
	public IReadOnlyList<int> SourceIds { get; init; } = [];

	/// <summary>The severity ranking of the asset (<c>bd.severity_ranking</c>).</summary>
	[JsonPropertyName("bd.severity_ranking")]
	public AsmSeverityRanking? SeverityRanking { get; init; }

	/// <summary>The last time the asset metadata changed (<c>bd.last_metadata_change</c>).</summary>
	[JsonPropertyName("bd.last_metadata_change")]
	public DateTimeOffset? LastMetadataChange { get; init; }

	/// <summary>Whether the asset is archived (<c>hidden</c>).</summary>
	[JsonPropertyName("hidden")]
	public bool? IsArchived { get; init; }

	/// <summary>The unique id of the Asset (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public string? Id { get; init; }

	/// <summary>
	/// Custom column values (<c>bd.tag_&lt;tag_id&gt;_&lt;type&gt;</c>) and any column this library does not model, by column name.
	/// </summary>
	[JsonExtensionData]
	public IDictionary<string, JsonElement>? AdditionalProperties { get; init; }
}
