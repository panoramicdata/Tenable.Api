using System.Text.RegularExpressions;

namespace Tenable.Api.Enclave;

/// <summary>The Enclave POSTs that only read, which a read-only client may send, and its GETs that change something, which it refuses.</summary>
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

	/// <summary>
	/// Whether a GET to <paramref name="relativePath"/> (no leading or trailing slash) changes something (sends a message,
	/// replaces a certificate...), so a read-only client refuses it.
	/// </summary>
	public static bool IsSideEffectGet(string relativePath) => SideEffectGets().IsMatch(relativePath);

	// One alternative per GET that changes something; placeholders as [^/]+. Refused to be safe: a deployment scanner's download carries its token, and Tenable does not say whether producing it renews the token.
	[GeneratedRegex(@"^public/consec/api/v1/scanners/[^/]+/download$", RegexOptions.CultureInvariant)]
	private static partial Regex SideEffectGets();
}
