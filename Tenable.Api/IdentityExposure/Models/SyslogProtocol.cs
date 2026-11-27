using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>The protocol a Syslog notifier sends messages with.</summary>
public enum SyslogProtocol
{
	/// <summary>A value this library does not know.</summary>
	Unknown = 0,

	/// <summary>UDP.</summary>
	[JsonStringEnumMemberName("UDP")]
	Udp,

	/// <summary>TCP, optionally with TLS.</summary>
	[JsonStringEnumMemberName("TCP")]
	Tcp
}
