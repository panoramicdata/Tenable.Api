using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Server;

/// <summary>The state of the Tenable Vulnerability Management server (<c>GET server/status</c>).</summary>
public sealed class ServerStatus
{
	/// <summary>
	/// The status (<c>status</c>), such as <c>ready</c>, <c>loading</c>, <c>corrupt-db</c>, <c>feed-expired</c>,
	/// <c>eval-expired</c>, <c>locked</c>, <c>register</c>, <c>register-locked</c>, <c>download-failed</c> or
	/// <c>feed-error</c>.
	/// </summary>
	[JsonPropertyName("status")]
	public string? Status { get; init; }

	/// <summary>The HTTP-style status code (<c>code</c>), such as 200.</summary>
	[JsonPropertyName("code")]
	public int? Code { get; init; }
}
