using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.AccessControl;

/// <summary>What a permission applies to.</summary>
public enum PermissionObjectType
{
	/// <summary>A value this library does not know.</summary>
	Unknown = 0,

	/// <summary>One tag, given by UUID and name (<c>Tag</c>).</summary>
	[JsonStringEnumMemberName("Tag")]
	Tag,

	/// <summary>Every asset (<c>AllAssets</c>); only with the <c>CanView</c> and <c>CanScan</c> actions.</summary>
	[JsonStringEnumMemberName("AllAssets")]
	AllAssets,

	/// <summary>Every tag (<c>AllTags</c>).</summary>
	[JsonStringEnumMemberName("AllTags")]
	AllTags,

	/// <summary>Every object (<c>AllObjects</c>); system-generated only.</summary>
	[JsonStringEnumMemberName("AllObjects")]
	AllObjects
}
