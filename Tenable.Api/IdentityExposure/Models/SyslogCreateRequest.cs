using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>A Syslog notifier to create (<c>POST api/syslogs</c>).</summary>
public sealed class SyslogCreateRequest : SyslogTestRequest
{
	/// <summary>Whether to send notifications for deviances detected during the initial analysis, which can produce a large volume of notifications after a restart (<c>shouldNotifyOnInitialFullSecurityCheck</c>).</summary>
	[JsonPropertyName("shouldNotifyOnInitialFullSecurityCheck")]
	public required bool ShouldNotifyOnInitialFullSecurityCheck { get; init; }
}
