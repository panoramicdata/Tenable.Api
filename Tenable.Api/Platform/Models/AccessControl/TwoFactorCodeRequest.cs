using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.AccessControl;

/// <summary>The two-factor verification code a user received (<c>POST users/{user_id}/two-factor/verify-code</c>).</summary>
public sealed class TwoFactorCodeRequest
{
	/// <summary>The code (<c>verification_code</c>).</summary>
	[JsonPropertyName("verification_code")]
	public required string VerificationCode { get; init; }
}
