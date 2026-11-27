using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>A Syslog notifier: the server messages go to, and for which events.</summary>
public sealed class Syslog : Notifier
{
	/// <summary>The IP address or hostname of the Syslog server (<c>ip</c>).</summary>
	[JsonPropertyName("ip")]
	public string? Ip { get; init; }

	/// <summary>The port of the Syslog server (<c>port</c>).</summary>
	[JsonPropertyName("port")]
	public int? Port { get; init; }

	/// <summary>The protocol used to send messages to the Syslog server (<c>protocol</c>).</summary>
	[JsonPropertyName("protocol")]
	public SyslogProtocol? Protocol { get; init; }

	/// <summary>Whether messages are encrypted with TLS (<c>tls</c>).</summary>
	[JsonPropertyName("tls")]
	public bool? Tls { get; init; }

	/// <summary>The query expression that filters the Active Directory changes to send, as an <c>AND</c> or <c>OR</c> operator that holds a list of attribute conditions, such as <c>{"AND": [{"cn": "admin"}]}</c>, or <see langword="null"/> (<c>filterExpression</c>).</summary>
	[JsonPropertyName("filterExpression")]
	public SearchExpression? FilterExpression { get; init; }

	/// <summary>The ID of the relay that sends messages to the Syslog server, or <see langword="null"/> (<c>relayId</c>).</summary>
	[JsonPropertyName("relayId")]
	public int? RelayId { get; init; }
}
