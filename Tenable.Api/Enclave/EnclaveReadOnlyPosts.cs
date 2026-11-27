using System.Text.RegularExpressions;

namespace Tenable.Api.Enclave;

/// <summary>The Enclave POSTs that only read, which a read-only client may send.</summary>
internal static partial class EnclaveReadOnlyPosts
{
	/// <summary>Whether a POST to <paramref name="relativePath"/> (no leading or trailing slash) only reads.</summary>
	public static bool IsMatch(string relativePath) => Pattern().IsMatch(relativePath);

	// One alternative per read-only POST path; placeholders as [^/]+.
	[GeneratedRegex(
		@"^public/consec/api/v1/(?:"
			+ @"images/search|images/search/count|layers/search|layers/search/count|packages/search|packages/search/count"
			+ @"|vulns/search|vulns/search/count|scans/search|scanners/search"
			+ @"|exports/images/layers|exports/images/packages|exports/images/vulns"
			+ @"|exports/vulns/images|exports/vulns/layers|exports/vulns/packages|exports/sbom"
			+ @")$",
		RegexOptions.CultureInvariant)]
	private static partial Regex Pattern();
}
