using Refit;

namespace Tenable.Api.Asm.Models;

/// <summary>Discovery query parameters shared by the requests that add ASM domain sources.</summary>
public abstract class SourceDiscoveryOptions
{
	/// <summary>When <see langword="true"/>, no subdomain discovery: only the keyword's own hostname is added (<c>dont_discover</c>).</summary>
	[AliasAs("dont_discover")]
	public bool? DontDiscover { get; init; }

	/// <summary>When <see langword="true"/>, the assets are resolved to their current IP address on every extraction (<c>is_elastic</c>).</summary>
	[AliasAs("is_elastic")]
	public bool? IsElastic { get; init; }
}
