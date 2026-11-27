using System.Text.Json.Serialization;

namespace Tenable.Api.Enclave.Models;

/// <summary>The rows of a Container Security export.</summary>
/// <typeparam name="T">The row type.</typeparam>
public sealed class ExportResult<T>
{
	/// <summary>The rows (<c>items</c>).</summary>
	[JsonPropertyName("items")]
	public IReadOnlyList<T> Items { get; init; } = [];
}
