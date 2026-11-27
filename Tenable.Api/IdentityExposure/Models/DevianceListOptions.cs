using Refit;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>Optional query parameters of <c>GET api/infrastructures/{infrastructureId}/directories/{directoryId}/deviances</c>.</summary>
public sealed class DevianceListOptions : DeviancePageOptions
{
	/// <summary>Only resolved, or only unresolved, deviances (<c>resolved</c>); <see langword="null"/> for both.</summary>
	[AliasAs("resolved")]
	public DevianceResolution? Resolved { get; init; }
}
