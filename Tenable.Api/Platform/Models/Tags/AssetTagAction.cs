using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Tags;

/// <summary>Whether to add tags to assets or remove them.</summary>
public enum AssetTagAction
{
	/// <summary>A value this library does not know.</summary>
	Unknown = 0,

	/// <summary>Add the tags.</summary>
	[JsonStringEnumMemberName("add")]
	Add,

	/// <summary>Remove the tags.</summary>
	[JsonStringEnumMemberName("remove")]
	Remove
}
