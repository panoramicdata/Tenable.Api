using Refit;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>Optional query parameters of <c>GET api/export/profiles/{profileId}/checkers/{checkerId}</c>.</summary>
public sealed class DevianceExportOptions
{
	/// <summary>The language of the exported text (<c>language</c>), such as <c>en</c>.</summary>
	[AliasAs("language")]
	public string? Language { get; init; }

	/// <summary>Additional export parameters (<c>parameters</c>), passed through as given.</summary>
	[AliasAs("parameters")]
	public string? Parameters { get; init; }
}
