using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>Sets until when several deviances are ignored; a <see langword="null"/> date stops ignoring them.</summary>
public sealed class DeviancesIgnoreRequest
{
	/// <summary>The date and time until which the deviances are ignored, as an ISO timestamp. Set to <see langword="null"/> to stop ignoring them (<c>ignoreUntil</c>).</summary>
	[JsonPropertyName("ignoreUntil")]
	[JsonIgnore(Condition = JsonIgnoreCondition.Never)]
	public required DateTimeOffset? IgnoreUntil { get; init; }
}
