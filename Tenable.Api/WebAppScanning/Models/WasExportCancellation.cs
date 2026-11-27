using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>The result of cancelling a findings export.</summary>
public sealed class WasExportCancellation
{
	/// <summary>The job status, <c>CANCELLED</c> (<c>status</c>).</summary>
	[JsonPropertyName("status")]
	public string? Status { get; init; }
}
