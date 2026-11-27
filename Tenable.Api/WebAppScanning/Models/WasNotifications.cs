using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>Who is emailed when a scan completes.</summary>
public sealed class WasNotifications
{
	/// <summary>The email addresses (<c>emails</c>).</summary>
	[JsonPropertyName("emails")]
	public IReadOnlyList<string>? Emails { get; init; }
}
