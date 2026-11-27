using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>The status of a bulk operation.</summary>
public sealed class BulkStatus
{
	/// <summary>The status, such as <c>SUCCESS</c> (<c>status</c>).</summary>
	[JsonPropertyName("status")]
	public string? Status { get; init; }
}
