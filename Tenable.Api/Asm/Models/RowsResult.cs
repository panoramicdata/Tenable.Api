using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>How many rows an ASM edit or delete changed.</summary>
public sealed class RowsResult
{
	/// <summary>Rows changed by an edit (<c>affectedRows</c>).</summary>
	[JsonPropertyName("affectedRows")]
	public int? AffectedRows { get; init; }

	/// <summary>Rows removed by a delete (<c>numberOfRowsDeleted</c>).</summary>
	[JsonPropertyName("numberOfRowsDeleted")]
	public int? NumberOfRowsDeleted { get; init; }
}
