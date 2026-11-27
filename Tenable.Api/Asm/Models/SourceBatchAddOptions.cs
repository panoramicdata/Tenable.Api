using Refit;

namespace Tenable.Api.Asm.Models;

/// <summary>Optional query parameters of <c>POST sources/add</c>.</summary>
public sealed class SourceBatchAddOptions : SourceDiscoveryOptions
{
	/// <summary>When <see langword="true"/>, subdomain keywords add only what is under them, not their whole domains (<c>as_subdomains</c>).</summary>
	[AliasAs("as_subdomains")]
	public bool? AsSubdomains { get; init; }
}
