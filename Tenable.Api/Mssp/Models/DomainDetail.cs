using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>One domain of a customer account.</summary>
public sealed class DomainDetail
{
	/// <summary>The domain name (<c>domain_name</c>).</summary>
	[JsonPropertyName("domain_name")]
	public string? DomainName { get; init; }

	/// <summary>The host part of a secondary domain, such as <c>www</c> (<c>host_name</c>).</summary>
	[JsonPropertyName("host_name")]
	public string? HostName { get; init; }

	/// <summary>The status, such as <c>ACTIVE</c>, <c>ACTIVATION_PENDING</c> or <c>DISABLED</c> (<c>status</c>).</summary>
	[JsonPropertyName("status")]
	public string? Status { get; init; }

	/// <summary>The type, <c>PRIMARY</c> or <c>SECONDARY</c> (<c>type</c>).</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>When the domain was added (<c>date_added</c>).</summary>
	[JsonPropertyName("date_added")]
	public DateTimeOffset? DateAdded { get; init; }

	/// <summary>The email address of the user who added the domain (<c>user_name</c>).</summary>
	[JsonPropertyName("user_name")]
	public string? UserName { get; init; }
}
