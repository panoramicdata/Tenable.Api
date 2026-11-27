using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>The token that reporting tools use to read Identity Exposure reports.</summary>
public sealed class ReportAccessToken
{
	/// <summary>The report access token, the authentication token required to pull data from Tenable Cloud (<c>reportAccessToken</c>).</summary>
	[JsonPropertyName("reportAccessToken")]
	public string? Token { get; init; }
}
