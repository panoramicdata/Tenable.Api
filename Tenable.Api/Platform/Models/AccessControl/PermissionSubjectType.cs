using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.AccessControl;

/// <summary>Whom a permission is granted to.</summary>
public enum PermissionSubjectType
{
	/// <summary>A value this library does not know.</summary>
	Unknown = 0,

	/// <summary>One user, given by UUID and name (<c>User</c>).</summary>
	[JsonStringEnumMemberName("User")]
	User,

	/// <summary>One user group, given by UUID and name (<c>UserGroup</c>).</summary>
	[JsonStringEnumMemberName("UserGroup")]
	UserGroup,

	/// <summary>Every user (<c>AllUsers</c>).</summary>
	[JsonStringEnumMemberName("AllUsers")]
	AllUsers,

	/// <summary>Every administrator (<c>AllAdmins</c>).</summary>
	[JsonStringEnumMemberName("AllAdmins")]
	AllAdmins
}
