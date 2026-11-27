using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>Marks alerts read or archived (<c>PATCH api/alerts/{id}</c>, <c>PATCH api/profiles/{profileId}/alerts</c>).</summary>
public sealed class AlertUpdateRequest
{
	/// <summary>Whether to archive the alert (<c>archived</c>).</summary>
	[JsonPropertyName("archived")]
	public bool? Archived { get; init; }

	/// <summary>Whether to mark the alert as read (<c>read</c>).</summary>
	[JsonPropertyName("read")]
	public bool? Read { get; init; }
}
