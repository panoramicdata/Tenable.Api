# Tenable Platform & Settings: Access Control (Groups)

Client: `TenableCloudClient.Platform`. Source: the `tenable-platform-settings.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Access Control (Groups)`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `groups` | `IPlatformUserGroups.ListAsync` | `PlatformUserGroupsTests.List_GetsAndReadsGroups` |
| POST | `groups` | `IPlatformUserGroups.CreateAsync` | `PlatformUserGroupsTests.Create_PostsGroup` |
| PUT | `groups/{group_uuid}` | `IPlatformUserGroups.UpdateAsync` | `PlatformUserGroupsTests.Update_PutsGroupWithoutUnsetSamlSetting` |
| DELETE | `groups/{group_uuid}` | `IPlatformUserGroups.DeleteAsync` | `PlatformUserGroupsTests.Delete_DeletesGroup` |
| GET | `groups/{group_uuid}/users` | `IPlatformUserGroups.ListUsersAsync` | `PlatformUserGroupsTests.ListUsers_GetsAndReadsUsers` |
| POST | `groups/{group_uuid}/users/{user_uuid}` | `IPlatformUserGroups.AddUserAsync` | `PlatformUserGroupsTests.AddUser_PostsMembership` |
| DELETE | `groups/{group_uuid}/users/{user_uuid}` | `IPlatformUserGroups.RemoveUserAsync` | `PlatformUserGroupsTests.RemoveUser_DeletesMembership` |
