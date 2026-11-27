using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>A deviance: an AD object that does not comply with a checker, for one reason.</summary>
public sealed class Deviance
{
	/// <summary>The ID of the deviance (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public int Id { get; init; }

	/// <summary>The ID of the directory that the deviant AD object belongs to (<c>directoryId</c>).</summary>
	[JsonPropertyName("directoryId")]
	public int? DirectoryId { get; init; }

	/// <summary>The ID of the checker that detected the deviance (<c>checkerId</c>).</summary>
	[JsonPropertyName("checkerId")]
	public int? CheckerId { get; init; }

	/// <summary>The ID of the security profile that the deviance was detected for (<c>profileId</c>).</summary>
	[JsonPropertyName("profileId")]
	public int? ProfileId { get; init; }

	/// <summary>The ID of the deviant AD object (<c>adObjectId</c>).</summary>
	[JsonPropertyName("adObjectId")]
	public int? AdObjectId { get; init; }

	/// <summary>The ID of the reason for the deviance (<c>reasonId</c>).</summary>
	[JsonPropertyName("reasonId")]
	public int? ReasonId { get; init; }

	/// <summary>The ID of the event that resolved the deviance, or <see langword="null"/> if the deviance is not resolved (<c>resolvedEventId</c>).</summary>
	[JsonPropertyName("resolvedEventId")]
	public long? ResolvedEventId { get; init; }

	/// <summary>An ISO timestamp indicating the date and time when the deviance was resolved, or <see langword="null"/> if it is not resolved (<c>resolvedAt</c>).</summary>
	[JsonPropertyName("resolvedAt")]
	public DateTimeOffset? ResolvedAt { get; init; }

	/// <summary>The ID of the event that created the deviance (<c>createdEventId</c>).</summary>
	[JsonPropertyName("createdEventId")]
	public long? CreatedEventId { get; init; }

	/// <summary>An ISO timestamp indicating the date and time of the event that created the deviance (<c>eventDate</c>).</summary>
	[JsonPropertyName("eventDate")]
	public DateTimeOffset? EventDate { get; init; }

	/// <summary>An ISO timestamp indicating the date and time until which the deviance is ignored, or <see langword="null"/> if it is not ignored (<c>ignoreUntil</c>).</summary>
	[JsonPropertyName("ignoreUntil")]
	public DateTimeOffset? IgnoreUntil { get; init; }

	/// <summary>A string identifier of the deviance, unique among deviances that are not resolved (<c>devianceProviderId</c>).</summary>
	[JsonPropertyName("devianceProviderId")]
	public string? DevianceProviderId { get; init; }

	/// <summary>The incriminating attributes that cause the deviance (<c>attributes</c>).</summary>
	[JsonPropertyName("attributes")]
	public IReadOnlyList<AttributeValue> Attributes { get; init; } = [];

	/// <summary>The description of the deviance, as a localized template and its placeholders (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public DevianceDescription? Description { get; init; }
}
