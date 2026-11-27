using Tenable.Api.Platform.Models.AccessControl;

namespace Tenable.Api.Test.Support;

/// <summary>Canned users and permissions shared by the Platform access control tests, and what they read as.</summary>
internal static class PlatformAccessControlTestKit
{
	public const string UserUuid = "0d67d2fa-558c-4f89-b506-41b4b73101e1";

	public const string UserJson = """
		{"uuid": "0d67d2fa-558c-4f89-b506-41b4b73101e1", "id": 2247978, "user_name": "admin@example.com", "username": "admin@example.com",
		"email": "admin@example.com", "name": "Admin User", "type": "local", "permissions": 64,
		"rbac_roles": [{"name": "Administrator", "uuid": "a1b2c3d4-e5f6-7890-abcd-ef1234567890"}], "ui_permitted": true, "ui_saml_only": false,
		"api_permitted": true, "last_login_attempt": 1736064270871, "login_fail_count": 0, "login_fail_total": 5, "last_apikey_access": 1782787386952,
		"enabled": true, "undeletable": true, "two_factor": {"sms_phone": "15555550100", "sms_enabled": 1, "email_enabled": 0},
		"group_uuids": ["f3cd0bb2-cabb-4825-9d0c-49c77fe5fba7", "00000000-0000-0000-0000-000000000000"], "lockout": 0,
		"preferences": {"enableExplore": "true", "defaultApp": "null"}, "container_uuid": "f8973c82-01a7-4aee-9754-4a61e3b3e70e",
		"lastlogin": 1759474102779, "uuid_id": "0d67d2fa-558c-4f89-b506-41b4b73101e1", "object": "user"}
		""";

	public const string PermissionJson = """
		{"permission_uuid": "c3d4e5f6-a7b8-9012-cdef-234567890abc", "name": "Tag owner permissions",
		"subjects": [{"type": "User", "uuid": "d4e5f6a7-b8c9-0123-def4-567890abcdef", "name": "user2@example.com"}, {"type": "AllAdmins"}],
		"actions": ["CanUse", "CanEdit"], "objects": [{"type": "Tag", "uuid": "e5f6a7b8-c9d0-1234-ef56-7890abcdef12", "name": "Location:Headquarters"}],
		"created_at": 1770068126620, "created_by": "user2@example.com", "updated_at": 1790149360591, "updated_by": "admin@example.com"}
		""";

	/// <summary>What <see cref="UserJson"/> reads as.</summary>
	public static User ExpectedUser() => new()
	{
		Uuid = UserUuid,
		Id = 2247978,
		AccountName = "admin@example.com",
		Username = "admin@example.com",
		Email = "admin@example.com",
		Name = "Admin User",
		Type = "local",
		Permissions = 64,
		RbacRoles = [new UserRoleSummary { Name = "Administrator", Uuid = "a1b2c3d4-e5f6-7890-abcd-ef1234567890" }],
		UiPermitted = true,
		UiSamlOnly = false,
		ApiPermitted = true,
		LastLoginAttempt = 1736064270871,
		LoginFailCount = 0,
		LoginFailTotal = 5,
		LastApiKeyAccess = 1782787386952,
		Enabled = true,
		Undeletable = true,
		TwoFactor = new UserTwoFactor { SmsPhone = "15555550100", SmsEnabled = true, EmailEnabled = false },
		GroupUuids = ["f3cd0bb2-cabb-4825-9d0c-49c77fe5fba7", "00000000-0000-0000-0000-000000000000"],
		Lockout = 0,
		Preferences = new Dictionary<string, string> { ["enableExplore"] = "true", ["defaultApp"] = "null" },
		ContainerUuid = "f8973c82-01a7-4aee-9754-4a61e3b3e70e",
		LastLogin = 1759474102779,
		UuidId = UserUuid,
		ObjectType = "user"
	};

	/// <summary>What <see cref="PermissionJson"/> reads as.</summary>
	public static AccessPermissionDetails ExpectedPermission() => new()
	{
		PermissionUuid = "c3d4e5f6-a7b8-9012-cdef-234567890abc",
		Name = "Tag owner permissions",
		Subjects =
		[
			new PermissionSubject { Type = PermissionSubjectType.User, Uuid = "d4e5f6a7-b8c9-0123-def4-567890abcdef", Name = "user2@example.com" },
			new PermissionSubject { Type = PermissionSubjectType.AllAdmins }
		],
		Actions = ["CanUse", "CanEdit"],
		Objects = [new PermissionObject { Type = PermissionObjectType.Tag, Uuid = "e5f6a7b8-c9d0-1234-ef56-7890abcdef12", Name = "Location:Headquarters" }],
		CreatedAt = 1770068126620,
		CreatedBy = "user2@example.com",
		UpdatedAt = 1790149360591,
		UpdatedBy = "admin@example.com"
	};
}
