using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>A Syslog notifier: the server messages go to, and for which events.</summary>
public sealed class Syslog
{
	/// <summary>The ID of the notifier (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public int Id { get; init; }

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

	/// <summary>The minimum severity that triggers a notification (<c>criticityThreshold</c>).</summary>
	[JsonPropertyName("criticityThreshold")]
	public int? CriticityThreshold { get; init; }

	/// <summary>The description of the notifier (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; }

	/// <summary>The query expression that filters the Active Directory changes to send, as an <c>AND</c> or <c>OR</c> operator that holds a list of attribute conditions, such as <c>{"AND": [{"cn": "admin"}]}</c>, or <see langword="null"/> (<c>filterExpression</c>).</summary>
	[JsonPropertyName("filterExpression")]
	public SearchExpression? FilterExpression { get; init; }

	/// <summary>The event type that triggers a message: <c>adObjectChanges</c> for each Active Directory change, <c>deviances</c> for each new deviance, <c>attacks</c> for each attack, or <c>healthChecks</c> for each change in health check status (<c>inputType</c>).</summary>
	[JsonPropertyName("inputType")]
	public NotifierInputType? InputType { get; init; }

	/// <summary>The IDs of the directories that the notifier sends notifications for (<c>directories</c>).</summary>
	[JsonPropertyName("directories")]
	public IReadOnlyList<int> Directories { get; init; } = [];

	/// <summary>The IDs of the checkers that the notifier sends notifications for, or <see langword="null"/> (<c>checkers</c>).</summary>
	[JsonPropertyName("checkers")]
	public IReadOnlyList<int> Checkers { get; init; } = [];

	/// <summary>The IDs of the attack types that the notifier sends notifications for, or <see langword="null"/> (<c>attackTypes</c>).</summary>
	[JsonPropertyName("attackTypes")]
	public IReadOnlyList<int> AttackTypes { get; init; } = [];

	/// <summary>The IDs of the security profiles that the notifier sends notifications for, or <see langword="null"/> (<c>profiles</c>).</summary>
	[JsonPropertyName("profiles")]
	public IReadOnlyList<int> Profiles { get; init; } = [];

	/// <summary>Whether the notifier sends notifications for deviances detected during the initial analysis (<c>shouldNotifyOnInitialFullSecurityCheck</c>).</summary>
	[JsonPropertyName("shouldNotifyOnInitialFullSecurityCheck")]
	public bool? ShouldNotifyOnInitialFullSecurityCheck { get; init; }

	/// <summary>The ID of the relay that sends messages to the Syslog server, or <see langword="null"/> (<c>relayId</c>).</summary>
	[JsonPropertyName("relayId")]
	public int? RelayId { get; init; }

	/// <summary>The names of the health checks that the notifier sends notifications for, or <see langword="null"/> (<c>healthCheckNames</c>).</summary>
	[JsonPropertyName("healthCheckNames")]
	public IReadOnlyList<string> HealthCheckNames { get; init; } = [];
}
