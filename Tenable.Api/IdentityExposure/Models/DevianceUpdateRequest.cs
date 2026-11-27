using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>Sets until when a deviance is ignored (<c>PATCH .../deviances/{id}</c>).</summary>
public sealed class DevianceUpdateRequest
{
	/// <summary>The date and time until which the deviance is ignored, as an ISO timestamp. Set to <see langword="null"/> to stop ignoring it (<c>ignoreUntil</c>).</summary>
	/// <remarks>Always sent, so leaving it <see langword="null"/> stops ignoring the deviance.</remarks>
	[JsonPropertyName("ignoreUntil")]
	[JsonIgnore(Condition = JsonIgnoreCondition.Never)]
	public DateTimeOffset? IgnoreUntil { get; init; }
}
