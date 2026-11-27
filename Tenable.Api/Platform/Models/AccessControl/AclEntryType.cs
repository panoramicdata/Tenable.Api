using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.AccessControl;

/// <summary>Whom an access control list entry applies to.</summary>
public enum AclEntryType
{
	/// <summary>A value this library does not know.</summary>
	Unknown = 0,

	/// <summary>Everyone without an entry of their own (<c>default</c>).</summary>
	[JsonStringEnumMemberName("default")]
	Default,

	/// <summary>One user (<c>user</c>).</summary>
	[JsonStringEnumMemberName("user")]
	User,

	/// <summary>One user group (<c>group</c>).</summary>
	[JsonStringEnumMemberName("group")]
	Group
}
