using Refit;

namespace Tenable.Api.Asm.Models;

/// <summary>Optional query parameters of <c>POST source/add</c>.</summary>
public sealed class SourceAddOptions : SourceDiscoveryOptions
{
	/// <summary>When <see langword="true"/>, a subdomain keyword adds only what is under it, not its whole domain (<c>as_subdomain</c>).</summary>
	[AliasAs("as_subdomain")]
	public bool? AsSubdomain { get; init; }
}
