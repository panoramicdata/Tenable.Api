using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>An alert raised by a deviance.</summary>
public sealed class Alert
{
	/// <summary>The ID of the alert (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public int Id { get; init; }

	/// <summary>The ID of the deviance that triggered the alert (<c>devianceId</c>).</summary>
	[JsonPropertyName("devianceId")]
	public int? DevianceId { get; init; }

	/// <summary>Whether the alert is archived (<c>archived</c>).</summary>
	[JsonPropertyName("archived")]
	public bool? Archived { get; init; }

	/// <summary>Whether the alert has been read (<c>read</c>).</summary>
	[JsonPropertyName("read")]
	public bool? Read { get; init; }

	/// <summary>An ISO timestamp indicating the date and time when the alert was raised (<c>date</c>).</summary>
	[JsonPropertyName("date")]
	public DateTimeOffset? Date { get; init; }

	/// <summary>The ID of the directory where the deviance was detected (<c>directoryId</c>).</summary>
	[JsonPropertyName("directoryId")]
	public int? DirectoryId { get; init; }

	/// <summary>The ID of the infrastructure where the deviance was detected (<c>infrastructureId</c>).</summary>
	[JsonPropertyName("infrastructureId")]
	public int? InfrastructureId { get; init; }
}
