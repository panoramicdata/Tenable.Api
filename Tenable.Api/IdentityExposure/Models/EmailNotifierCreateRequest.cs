using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>An email notifier to create (<c>POST api/email-notifiers</c>).</summary>
public sealed class EmailNotifierCreateRequest : EmailNotifierTestRequest
{
	/// <summary>Whether to send notifications for deviances detected during the initial analysis, which can produce a large volume of notifications after a restart (<c>shouldNotifyOnInitialFullSecurityCheck</c>).</summary>
	[JsonPropertyName("shouldNotifyOnInitialFullSecurityCheck")]
	public required bool ShouldNotifyOnInitialFullSecurityCheck { get; init; }
}
