using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>The settings shared by email and Syslog notifiers: which events, directories, checkers, attack types and profiles they notify about.</summary>
public abstract class Notifier
{
	/// <summary>The ID of the notifier (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public int Id { get; init; }

	/// <summary>The minimum severity that triggers a notification (<c>criticityThreshold</c>).</summary>
	[JsonPropertyName("criticityThreshold")]
	public int? CriticityThreshold { get; init; }

	/// <summary>The IDs of the directories that the notifier sends notifications for (<c>directories</c>).</summary>
	[JsonPropertyName("directories")]
	public IReadOnlyList<int> Directories { get; init; } = [];

	/// <summary>The description of the notifier (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; }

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

	/// <summary>The event type that triggers a notification (<c>inputType</c>): each new deviance, each attack, each change in health check status, or (Syslog only) each Active Directory change.</summary>
	[JsonPropertyName("inputType")]
	public NotifierInputType? InputType { get; init; }

	/// <summary>The names of the health checks that the notifier sends notifications for, or <see langword="null"/> (<c>healthCheckNames</c>).</summary>
	[JsonPropertyName("healthCheckNames")]
	public IReadOnlyList<string> HealthCheckNames { get; init; } = [];
}
