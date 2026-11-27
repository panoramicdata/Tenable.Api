using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>The account lockout policy (<c>GET</c> and <c>PATCH api/lockout-policy</c>); when changing it, <see langword="null"/> properties are left unchanged.</summary>
public sealed class LockoutPolicy
{
	/// <summary>Whether the lockout policy is enabled (<c>enabled</c>).</summary>
	[JsonPropertyName("enabled")]
	public bool? Enabled { get; init; }

	/// <summary>The length of time a locked account stays locked (<c>lockoutDuration</c>).</summary>
	[JsonPropertyName("lockoutDuration")]
	public int? LockoutDuration { get; init; }

	/// <summary>The number of failed sign-in attempts that locks an account (<c>failedAttemptThreshold</c>).</summary>
	[JsonPropertyName("failedAttemptThreshold")]
	public int? FailedAttemptThreshold { get; init; }

	/// <summary>The period in which failed sign-in attempts are counted toward the threshold (<c>failedAttemptPeriod</c>).</summary>
	[JsonPropertyName("failedAttemptPeriod")]
	public int? FailedAttemptPeriod { get; init; }
}
