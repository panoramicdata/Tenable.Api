using System.Text.RegularExpressions;

namespace Tenable.Api.ExposureManagement;

/// <summary>The Exposure Management POSTs that only read, which a read-only client may send, and its GETs that change something, which it refuses.</summary>
internal static partial class ExposureManagementReadOnlyPosts
{
	/// <summary>Whether a POST to <paramref name="relativePath"/> (no leading or trailing slash) only reads.</summary>
	public static bool IsMatch(string relativePath) => Pattern().IsMatch(relativePath);

	// One alternative per read-only POST path; placeholders as [^/]+. The searches only read, and requesting an export
	// only prepares a download.
	[GeneratedRegex(
		@"^api/v1/(?:"
			+ @"t1/apa/top-attack-paths/search"
			+ @"|t1/apa/top-attack-techniques/search"
			+ @"|export/attack-path"
			+ @"|export/attack-technique"
			+ @"|export/mitre-heatmap"
			+ @"|t1/inventory/assets/search"
			+ @"|t1/inventory/findings/search"
			+ @"|t1/inventory/software/search"
			+ @"|t1/inventory/export/assets"
			+ @"|t1/inventory/export/findings"
			+ @"|t1/tags/search"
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
