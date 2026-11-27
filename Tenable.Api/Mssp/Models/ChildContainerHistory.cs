using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>The change history of a parent account's child containers.</summary>
public sealed class ChildContainerHistory
{
	/// <summary>The changes (<c>history</c>).</summary>
	[JsonPropertyName("history")]
	public IReadOnlyList<ChildContainerChange> History { get; init; } = [];
}
