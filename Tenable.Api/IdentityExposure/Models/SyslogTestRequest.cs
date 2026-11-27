using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>A Syslog notifier to send a test message with, without saving it (<c>POST api/syslogs/test-message</c>).</summary>
public class SyslogTestRequest : NotifierTestRequestBase
{
	/// <summary>The IP address or hostname of the Syslog server (<c>ip</c>).</summary>
	[JsonPropertyName("ip")]
	public required string Ip { get; init; }

	/// <summary>The port of the Syslog server (<c>port</c>).</summary>
	[JsonPropertyName("port")]
	public required int Port { get; init; }

	/// <summary>The protocol used to send messages to the Syslog server (<c>protocol</c>).</summary>
	[JsonPropertyName("protocol")]
	public required SyslogProtocol Protocol { get; init; }

	/// <summary>Whether to encrypt messages with TLS. Applies only when <c>protocol</c> is <c>TCP</c> (<c>tls</c>).</summary>
	[JsonPropertyName("tls")]
	public required bool Tls { get; init; }

	/// <summary>The ID of the relay that sends messages to the Syslog server, when the server is reachable only through a Secure Relay (<c>relayId</c>).</summary>
	[JsonPropertyName("relayId")]
	public int? RelayId { get; init; }

	/// <summary>A query expression that filters the Active Directory changes to send. Applies when <c>inputType</c> is <c>adObjectChanges</c>. An expression is an <c>AND</c> or <c>OR</c> operator that holds a list of conditions, each pairing an attribute name with a value, such as <c>{"AND": [{"cn": "admin"}]}</c>. A single condition can also stand alone. A condition matches attribute values that contain the specified text, regardless of case, and an unrecognized operator matches nothing (<c>filterExpression</c>).</summary>
	[JsonPropertyName("filterExpression")]
	public SearchExpression? FilterExpression { get; init; }

	/// <summary>The names of the health checks to send notifications for. Required when <c>inputType</c> is <c>healthChecks</c> (<c>healthCheckNames</c>).</summary>
	[JsonPropertyName("healthCheckNames")]
	public IReadOnlyList<string>? HealthCheckNames { get; init; }
}
