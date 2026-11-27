using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.AccessControl;

/// <summary>A user's two-factor authentication settings.</summary>
public sealed class UserTwoFactor
{
	/// <summary>The phone number codes are sent to (<c>sms_phone</c>), starting with <c>+</c> and the country code.</summary>
	[JsonPropertyName("sms_phone")]
	public string? SmsPhone { get; init; }

	/// <summary>Whether SMS two-factor authentication is enabled (<c>sms_enabled</c>, sent as 1 or 0).</summary>
	[JsonPropertyName("sms_enabled")]
	public bool? SmsEnabled { get; init; }

	/// <summary>Whether codes are also sent by email (<c>email_enabled</c>, sent as 1 or 0).</summary>
	[JsonPropertyName("email_enabled")]
	public bool? EmailEnabled { get; init; }
}
