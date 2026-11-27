using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>The channel of an ASM subscription notification.</summary>
public enum SubscriptionNotificationType
{
	/// <summary>A value this library does not know.</summary>
	Unknown = 0,

	/// <summary>Email.</summary>
	[JsonStringEnumMemberName("email")]
	Email,

	/// <summary>A Slack incoming webhook.</summary>
	[JsonStringEnumMemberName("slack")]
	Slack,

	/// <summary>ServiceNow.</summary>
	[JsonStringEnumMemberName("servicenow")]
	ServiceNow
}
