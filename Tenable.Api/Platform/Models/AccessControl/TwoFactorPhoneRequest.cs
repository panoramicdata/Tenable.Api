using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.AccessControl;

/// <summary>The phone to send a two-factor verification code to (<c>POST users/{user_id}/two-factor/send-verification</c>).</summary>
public sealed class TwoFactorPhoneRequest
{
	/// <summary>The phone number (<c>sms_phone</c>), starting with <c>+</c> and the country code.</summary>
	[JsonPropertyName("sms_phone")]
	public required string SmsPhone { get; init; }
}
