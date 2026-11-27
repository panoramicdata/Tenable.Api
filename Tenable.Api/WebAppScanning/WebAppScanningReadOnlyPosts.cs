using System.Text.RegularExpressions;

namespace Tenable.Api.WebAppScanning;

/// <summary>The Web App Scanning POSTs that only read, which a read-only client may send, and its GETs that change something, which it refuses.</summary>
internal static partial class WebAppScanningReadOnlyPosts
{
	/// <summary>Whether a POST to <paramref name="relativePath"/> (no leading or trailing slash) only reads.</summary>
	public static bool IsMatch(string relativePath) => Pattern().IsMatch(relativePath);

	// One alternative per read-only POST path; placeholders as [^/]+. The searches only read, and requesting a findings
	// export only prepares a download (cancelling one is a write).
	[GeneratedRegex(
		@"^was/(?:"
			+ @"v2/configs/search"
			+ @"|v2/configs/[^/]+/scans/search"
			+ @"|v2/scans/[^/]+/vulnerabilities/search"
			+ @"|v2/user-templates/search"
			+ @"|v2/vulnerabilities/search"
			+ @"|v1/export/vulns"
			+ @")$",
		RegexOptions.CultureInvariant)]
	private static partial Regex Pattern();

	/// <summary>
	/// Whether a GET to <paramref name="relativePath"/> (no leading or trailing slash) changes something (sends a message,
	/// replaces a certificate...), so a read-only client refuses it.
	/// </summary>
	public static bool IsSideEffectGet(string relativePath) => SideEffectGets().IsMatch(relativePath);

	// One alternative per GET that changes something; placeholders as [^/]+.
	[GeneratedRegex(@"^(?!)$", RegexOptions.CultureInvariant)]
	private static partial Regex SideEffectGets();
}
