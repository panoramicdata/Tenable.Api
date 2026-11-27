using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Exclusions;

/// <summary>The properties shared by scan exclusions and agent exclusions.</summary>
public abstract class ExclusionBase
{
	/// <summary>The exclusion ID (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public int? Id { get; init; }

	/// <summary>The exclusion UUID (<c>uuid</c>).</summary>
	[JsonPropertyName("uuid")]
	public string? Uuid { get; init; }

	/// <summary>The exclusion name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The exclusion description (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; }

	/// <summary>When the exclusion applies (<c>schedule</c>).</summary>
	[JsonPropertyName("schedule")]
	public ExclusionSchedule? Schedule { get; init; }

	/// <summary>When the exclusion was created (<c>creation_date</c>, epoch seconds).</summary>
	[JsonPropertyName("creation_date")]
	public DateTimeOffset? CreationDate { get; init; }

	/// <summary>When the exclusion was last changed (<c>last_modification_date</c>, epoch seconds).</summary>
	[JsonPropertyName("last_modification_date")]
	public DateTimeOffset? LastModificationDate { get; init; }
}
