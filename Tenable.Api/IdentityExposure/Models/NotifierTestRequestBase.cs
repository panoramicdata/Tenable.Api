using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>The fields an email and a Syslog notifier share: what triggers a notification, and for which directories.</summary>
public abstract class NotifierTestRequestBase
{
	/// <summary>The minimum severity that triggers a notification (<c>criticityThreshold</c>).</summary>
	[JsonPropertyName("criticityThreshold")]
	public required int CriticityThreshold { get; init; }

	/// <summary>The IDs of the directories to send notifications for (<c>directories</c>).</summary>
	[JsonPropertyName("directories")]
	public required IReadOnlyList<int> Directories { get; init; }

	/// <summary>A description of the notifier (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; }

	/// <summary>
	/// What triggers a notification (<c>inputType</c>): <c>deviances</c> for each new deviance, <c>attacks</c> for each
	/// attack, <c>healthChecks</c> for each change in health check status, or (Syslog only) <c>adObjectChanges</c> for each
	/// Active Directory change.
	/// </summary>
	[JsonPropertyName("inputType")]
	public required NotifierInputType InputType { get; init; }

	/// <summary>The IDs of the checkers to send notifications for. Required when <c>inputType</c> is <c>deviances</c> (<c>checkers</c>).</summary>
	[JsonPropertyName("checkers")]
	public IReadOnlyList<int>? Checkers { get; init; }

	/// <summary>The IDs of the security profiles to send notifications for. Required when <c>inputType</c> is <c>deviances</c> or <c>attacks</c> (<c>profiles</c>).</summary>
	[JsonPropertyName("profiles")]
	public IReadOnlyList<int>? Profiles { get; init; }

	/// <summary>The IDs of the attack types to send notifications for. Required when <c>inputType</c> is <c>attacks</c> (<c>attackTypes</c>).</summary>
	[JsonPropertyName("attackTypes")]
	public IReadOnlyList<int>? AttackTypes { get; init; }
}
