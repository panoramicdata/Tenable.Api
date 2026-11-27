# Tenable Platform & Settings: Permissions

Client: `TenableCloudClient.Platform`. Source: the `tenable-platform-settings.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Permissions`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `permissions/{object_type}/{object_id}` | `IPlatformObjectPermissions.GetAsync` | `PlatformObjectPermissionsTests.Get_GetsByWireTypeAndReadsAcl` |
| PUT | `permissions/{object_type}/{object_id}` | `IPlatformObjectPermissions.UpdateAsync` | `PlatformObjectPermissionsTests.Update_PutsAcl` |
