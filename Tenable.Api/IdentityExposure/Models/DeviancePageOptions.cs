using Refit;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>
/// Paging query parameters of the deviance lists and searches, by page or by the last deviance seen. When
/// <see cref="BatchSize"/> is set, it takes precedence over <see cref="PageOptions.Page"/> and
/// <see cref="PageOptions.PerPage"/>.
/// </summary>
public class DeviancePageOptions : PageOptions
{
	/// <summary>How many deviances to return when paging with <see cref="LastIdentifierSeen"/> (<c>batchSize</c>).</summary>
	[AliasAs("batchSize")]
	public int? BatchSize { get; init; }

	/// <summary>The ID of the last deviance of the previous page, to return the next page (<c>lastIdentifierSeen</c>).</summary>
	[AliasAs("lastIdentifierSeen")]
	public int? LastIdentifierSeen { get; init; }
}
