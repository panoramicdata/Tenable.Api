using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>An email notifier: who is emailed, and for which deviances, attacks or health checks.</summary>
public sealed class EmailNotifier : Notifier
{
	/// <summary>The email address that receives the notifications (<c>address</c>).</summary>
	[JsonPropertyName("address")]
	public string? Address { get; init; }
}
