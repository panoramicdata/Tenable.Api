# Identity Exposure: Roles

Client: `TenableIdentityExposureClient`. Source: the `identity-exposure.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Roles`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `api/roles` | `IIdentityExposureRoles.ListAsync` | `IdentityExposureRolesTests.List_SendsGetAndReadsRoles` |
| POST | `api/roles` | `IIdentityExposureRoles.CreateAsync` | `IdentityExposureRolesTests.Create_PostsArrayOfRoles` |
| GET | `api/roles/{id}` | `IIdentityExposureRoles.GetAsync` | `IdentityExposureRolesTests.Get_SendsIdAndReadsRole` |
| PATCH | `api/roles/{id}` | `IIdentityExposureRoles.UpdateAsync` | `IdentityExposureRolesTests.Update_PatchesOnlyTheGivenFields` |
| DELETE | `api/roles/{id}` | `IIdentityExposureRoles.DeleteAsync` | `IdentityExposureRolesTests.Delete_SendsDelete` |
| PUT | `api/roles/{id}/permissions` | `IIdentityExposureRoles.SetPermissionsAsync` | `IdentityExposureRolesTests.SetPermissions_PutsEveryPermission` |
| POST | `api/roles/from/{fromId}` | `IIdentityExposureRoles.CopyAsync` | `IdentityExposureRolesTests.Copy_PostsName` |
| GET | `api/roles/user-creation-defaults` | `IIdentityExposureRoles.ListUserCreationDefaultsAsync` | `IdentityExposureRolesTests.ListUserCreationDefaults_SendsGet` |
