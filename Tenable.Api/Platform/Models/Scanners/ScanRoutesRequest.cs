using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Scanners;

/// <summary>The scan routes of a scanner group, replacing the current ones (<c>PUT scanner-groups/{group_id}/routes</c>).</summary>
public sealed class ScanRoutesRequest
{
	/// <summary>
	/// The routes (<c>routes</c>): host names (wildcards such as <c>*.example.net</c> allowed), addresses, CIDR ranges and
	/// address ranges such as <c>192.0.2.1-192.0.2.255</c>.
	/// </summary>
	[JsonPropertyName("routes")]
	public required IReadOnlyList<string> Routes { get; init; }
}
