using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>A person named in a quote.</summary>
public sealed class QuotePerson
{
	/// <summary>The first name (<c>firstname</c>).</summary>
	[JsonPropertyName("firstname")]
	public required string FirstName { get; init; }

	/// <summary>The last name (<c>lastname</c>).</summary>
	[JsonPropertyName("lastname")]
	public required string LastName { get; init; }
}
