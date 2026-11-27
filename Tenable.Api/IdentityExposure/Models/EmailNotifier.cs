using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>An email notifier: who is emailed, and for which deviances, attacks or health checks.</summary>
public sealed class EmailNotifier
{
	/// <summary>The ID of the notifier (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public int Id { get; init; }

	/// <summary>The email address that receives the notifications (<c>address</c>).</summary>
	[JsonPropertyName("address")]
	public string? Address { get; init; }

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

	/// <summary>The event type that triggers a notification: <c>deviances</c> for each new deviance, <c>attacks</c> for each attack, or <c>healthChecks</c> for each change in health check status (<c>inputType</c>).</summary>
	[JsonPropertyName("inputType")]
	public NotifierInputType? InputType { get; init; }

	/// <summary>The names of the health checks that the notifier sends notifications for, or <see langword="null"/> (<c>healthCheckNames</c>).</summary>
	[JsonPropertyName("healthCheckNames")]
	public IReadOnlyList<string> HealthCheckNames { get; init; } = [];
}
