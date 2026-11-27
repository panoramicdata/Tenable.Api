using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>An event: a change to an AD object that Identity Exposure recorded.</summary>
public sealed class AdEvent
{
	/// <summary>The ID of the event (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public long Id { get; init; }

	/// <summary>The ID of the AD object that the event changed (<c>adObjectId</c>).</summary>
	[JsonPropertyName("adObjectId")]
	public int? AdObjectId { get; init; }

	/// <summary>The ID of the directory where the event occurred (<c>directoryId</c>).</summary>
	[JsonPropertyName("directoryId")]
	public int? DirectoryId { get; init; }

	/// <summary>The type of the event, for example <c>Password changed</c>, or an empty string or <see langword="null"/> if the type is not set (<c>type</c>).</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>An ISO timestamp indicating the date and time when the event occurred (<c>date</c>).</summary>
	[JsonPropertyName("date")]
	public DateTimeOffset? Date { get; init; }
}
