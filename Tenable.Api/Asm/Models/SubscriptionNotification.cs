using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>Where an ASM subscription sends its alerts. Tenable requires <see cref="Type"/> and <see cref="Enabled"/> when sending one.</summary>
public sealed class SubscriptionNotification
{
	/// <summary>The channel (<c>type</c>).</summary>
	[JsonPropertyName("type")]
	public SubscriptionNotificationType? Type { get; init; }

	/// <summary>For email, the address (<c>email</c>).</summary>
	[JsonPropertyName("email")]
	public string? Email { get; init; }

	/// <summary>For Slack, the incoming webhook URL (<c>webhookUrl</c>).</summary>
	[JsonPropertyName("webhookUrl")]
	public string? WebhookUrl { get; init; }

	/// <summary>Whether the notification is on (<c>enabled</c>).</summary>
	[JsonPropertyName("enabled")]
	public bool? Enabled { get; init; }
}
