using Refit;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>Optional query parameters of <c>POST api/v1/t1/apa/top-attack-techniques/search</c>.</summary>
public sealed class AttackTechniqueSearchOptions : ExposurePageOptions
{
	/// <summary>Whether to leave out resolved techniques; Tenable's default is <see langword="true"/> (<c>exclude_resolved</c>).</summary>
	[AliasAs("exclude_resolved")]
	public bool? ExcludeResolved { get; init; }
}
