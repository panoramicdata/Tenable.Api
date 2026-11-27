using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.AccessControl;

/// <summary>A user's two-factor authentication settings (<c>PUT users/{user_id}/two-factor</c>).</summary>
public sealed class TwoFactorSettingsRequest
{
	/// <summary>Whether codes are also sent by email (<c>email_enabled</c>).</summary>
	[JsonPropertyName("email_enabled")]
	public required bool EmailEnabled { get; init; }

	/// <summary>Whether SMS two-factor authentication is enabled (<c>sms_enabled</c>); must be <see langword="true"/> to enable it.</summary>
	[JsonPropertyName("sms_enabled")]
	public required bool SmsEnabled { get; init; }

	/// <summary>The phone number (<c>sms_phone</c>), starting with <c>+</c> and the country code.</summary>
	[JsonPropertyName("sms_phone")]
	public required string SmsPhone { get; init; }
}
