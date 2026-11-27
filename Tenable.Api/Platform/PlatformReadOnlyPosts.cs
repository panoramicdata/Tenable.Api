using System.Text.RegularExpressions;

namespace Tenable.Api.Platform;

/// <summary>The Platform and Settings POSTs that only read, which a read-only client may send.</summary>
internal static partial class PlatformReadOnlyPosts
{
	/// <summary>Whether a POST to <paramref name="relativePath"/> (no leading or trailing slash) only reads.</summary>
	public static bool IsMatch(string relativePath) => Array.Exists(Patterns, pattern => pattern.IsMatch(relativePath));

	// Each agent's list, asked in turn (an array rather than ||, so every list is covered by any non-matching path).
	private static readonly Regex[] Patterns = [AccessAndAgents(), ScannersAndConnectors()];

	// Access control, agents, credentials, exclusions, permissions and server. One alternative per path; placeholders as [^/]+.
	[GeneratedRegex(@"^(?!)$", RegexOptions.CultureInvariant)]
	private static partial Regex AccessAndAgents();

	// Scanners, networks, connectors, profiles, recast rules and tags. One alternative per path; placeholders as [^/]+.
	[GeneratedRegex(@"^(?!)$", RegexOptions.CultureInvariant)]
	private static partial Regex ScannersAndConnectors();
}
