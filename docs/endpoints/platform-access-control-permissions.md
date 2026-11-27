# Tenable Platform & Settings: Access Control (Permissions)

Client: `TenableCloudClient.Platform`. Source: the `tenable-platform-settings.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Access Control (Permissions)`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `api/v3/access-control/permissions` | `IPlatformAccessPermissions.ListAsync` | `PlatformAccessPermissionsTests.List_GetsAndReadsPermissions` |
| POST | `api/v3/access-control/permissions` | `IPlatformAccessPermissions.CreateAsync` | `PlatformAccessPermissionsTests.Create_PostsPermission` |
| GET | `api/v3/access-control/permissions/{permission_uuid}` | `IPlatformAccessPermissions.GetAsync` | `PlatformAccessPermissionsTests.Get_GetsPermission` |
| PUT | `api/v3/access-control/permissions/{permission_uuid}` | `IPlatformAccessPermissions.UpdateAsync` | `PlatformAccessPermissionsTests.Update_PutsWholePermission` |
| DELETE | `api/v3/access-control/permissions/{permission_uuid}` | `IPlatformAccessPermissions.DeleteAsync` | `PlatformAccessPermissionsTests.Delete_DeletesPermission` |
| GET | `api/v3/access-control/permissions/user-groups/{user_group_uuid}` | `IPlatformAccessPermissions.ListForUserGroupAsync` | `PlatformAccessPermissionsTests.ListForUserGroup_GetsAndReadsAssignments` |
| GET | `api/v3/access-control/permissions/users/{user_uuid}` | `IPlatformAccessPermissions.ListForUserAsync` | `PlatformAccessPermissionsTests.ListForUser_GetsAssignments` |
| GET | `api/v3/access-control/permissions/users/me` | `IPlatformAccessPermissions.ListForCurrentUserAsync` | `PlatformAccessPermissionsTests.ListForCurrentUser_GetsMyAssignments` |
