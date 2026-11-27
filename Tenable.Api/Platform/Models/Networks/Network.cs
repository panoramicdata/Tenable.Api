using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Networks;

/// <summary>A network: a set of scanners and agents that scan one environment, keeping its assets apart.</summary>
/// <remarks>
/// <see cref="Created"/>, <see cref="Modified"/> and <see cref="Deleted"/> are Unix milliseconds, so they are kept as
/// numbers; <see cref="CreatedInSeconds"/> and <see cref="ModifiedInSeconds"/> are the same moments as dates.
/// </remarks>
public sealed class Network
{
	/// <summary>The network UUID (<c>uuid</c>); all zeros for the default network.</summary>
	[JsonPropertyName("uuid")]
	public string? Uuid { get; init; }

	/// <summary>The network name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The description (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; }

	/// <summary>Whether this is the default network (<c>is_default</c>).</summary>
	[JsonPropertyName("is_default")]
	public bool? IsDefault { get; init; }

	/// <summary>The owner's UUID (<c>owner_uuid</c>).</summary>
	[JsonPropertyName("owner_uuid")]
	public string? OwnerUuid { get; init; }

	/// <summary>The UUID of the user who created it (<c>created_by</c>).</summary>
	[JsonPropertyName("created_by")]
	public string? CreatedBy { get; init; }

	/// <summary>The UUID of the user who last changed it (<c>modified_by</c>).</summary>
	[JsonPropertyName("modified_by")]
	public string? ModifiedBy { get; init; }

	/// <summary>The UUID of the user who deleted it (<c>deleted_by</c>).</summary>
	[JsonPropertyName("deleted_by")]
	public string? DeletedBy { get; init; }

	/// <summary>When it was created (<c>created</c>), in Unix milliseconds.</summary>
	[JsonPropertyName("created")]
	public long? Created { get; init; }

	/// <summary>When it was last changed (<c>modified</c>), in Unix milliseconds.</summary>
	[JsonPropertyName("modified")]
	public long? Modified { get; init; }

	/// <summary>When it was deleted (<c>deleted</c>), in Unix milliseconds; <see langword="null"/> unless deleted.</summary>
	[JsonPropertyName("deleted")]
	public long? Deleted { get; init; }

	/// <summary>When it was created (<c>created_in_seconds</c>).</summary>
	[JsonPropertyName("created_in_seconds")]
	public DateTimeOffset? CreatedInSeconds { get; init; }

	/// <summary>When it was last changed (<c>modified_in_seconds</c>).</summary>
	[JsonPropertyName("modified_in_seconds")]
	public DateTimeOffset? ModifiedInSeconds { get; init; }

	/// <summary>How many days an asset not seen is kept before it is removed (<c>assets_ttl_days</c>).</summary>
	[JsonPropertyName("assets_ttl_days")]
	public int? AssetsTtlDays { get; init; }

	/// <summary>How many scanners the network has (<c>scanner_count</c>).</summary>
	[JsonPropertyName("scanner_count")]
	public int? ScannerCount { get; init; }
}
