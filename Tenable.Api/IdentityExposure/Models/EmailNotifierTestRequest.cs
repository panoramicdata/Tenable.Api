using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>An email notifier to send a test message with, without saving it (<c>POST api/email-notifiers/test-message</c>).</summary>
public class EmailNotifierTestRequest : NotifierTestRequestBase
{
	/// <summary>The email address that receives the notifications (<c>address</c>).</summary>
	[JsonPropertyName("address")]
	public required string Address { get; init; }
}
