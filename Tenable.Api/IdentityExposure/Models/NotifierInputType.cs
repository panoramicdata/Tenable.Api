using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>What triggers a Syslog or email notification.</summary>
public enum NotifierInputType
{
	/// <summary>A value this library does not know.</summary>
	Unknown = 0,

	/// <summary>Each new deviance.</summary>
	[JsonStringEnumMemberName("deviances")]
	Deviances,

	/// <summary>Each Active Directory change (Syslog only).</summary>
	[JsonStringEnumMemberName("adObjectChanges")]
	AdObjectChanges,

	/// <summary>Each attack.</summary>
	[JsonStringEnumMemberName("attacks")]
	Attacks,

	/// <summary>Each change in health check status.</summary>
	[JsonStringEnumMemberName("healthChecks")]
	HealthChecks
}
