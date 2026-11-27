using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Scanners;

/// <summary>A scanner group as <c>PUT scanner-groups/{group_id}</c> returns it.</summary>
/// <remarks>
/// <see cref="Created"/> and <see cref="Modified"/> are Unix milliseconds, so they are kept as numbers;
/// <see cref="CreatedInSeconds"/> and <see cref="ModifiedInSeconds"/> are the same moments as dates.
/// </remarks>
public sealed class ScannerGroupUpdateResult : ScannerGroupBase
{
	/// <summary>When the group was created (<c>created</c>), in Unix milliseconds.</summary>
	[JsonPropertyName("created")]
	public long? Created { get; init; }

	/// <summary>When the group was last changed (<c>modified</c>), in Unix milliseconds.</summary>
	[JsonPropertyName("modified")]
	public long? Modified { get; init; }

	/// <summary>When the group was created (<c>created_in_seconds</c>).</summary>
	[JsonPropertyName("created_in_seconds")]
	public DateTimeOffset? CreatedInSeconds { get; init; }

	/// <summary>When the group was last changed (<c>modified_in_seconds</c>).</summary>
	[JsonPropertyName("modified_in_seconds")]
	public DateTimeOffset? ModifiedInSeconds { get; init; }

	/// <summary>The container the group belongs to (<c>container_uuid</c>).</summary>
	[JsonPropertyName("container_uuid")]
	public string? ContainerUuid { get; init; }

	/// <summary>Whether the group is distributed (<c>distributed</c>).</summary>
	[JsonPropertyName("distributed")]
	public bool? Distributed { get; init; }
}
