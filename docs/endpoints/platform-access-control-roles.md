# Tenable Platform & Settings: Access Control (Roles)

Client: `TenableCloudClient.Platform`. Source: the `tenable-platform-settings.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Access Control (Roles)`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `access-control/v1/role-permissions` | `IPlatformRoles.ListPermissionsAsync` | `PlatformRolesTests.ListPermissions_GetsAndReadsPrivileges` |
| GET | `access-control/v1/roles` | `IPlatformRoles.ListAsync` | `PlatformRolesTests.List_GetsAndReadsRoles` |
| POST | `access-control/v1/roles` | `IPlatformRoles.CreateAsync` | `PlatformRolesTests.Create_PostsRole` |
| GET | `access-control/v1/roles/{role_uuid}` | `IPlatformRoles.GetAsync` | `PlatformRolesTests.Get_GetsRole` |
| PUT | `access-control/v1/roles/{role_uuid}` | `IPlatformRoles.UpdateAsync` | `PlatformRolesTests.Update_PutsOnlyTheValuesGiven` |
| DELETE | `access-control/v1/roles/{role_uuid}` | `IPlatformRoles.DeleteAsync` | `PlatformRolesTests.Delete_DeletesRole` |
