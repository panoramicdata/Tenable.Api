# Identity Exposure: Users

Client: `TenableIdentityExposureClient`. Source: the `identity-exposure.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Users`).

| Method | Path | Client method | Test |
|---|---|---|---|
| POST | `api/login` | `IIdentityExposureUsers.LoginAsync` | `IdentityExposureUsersTests.Login_PostsCredentialsAndReadsToken` |
| POST | `api/logout` | `IIdentityExposureUsers.LogoutAsync` | `IdentityExposureUsersTests.Logout_PostsWithoutBody` |
| GET | `api/users` | `IIdentityExposureUsers.ListAsync` | `IdentityExposureUsersTests.List_SendsGetAndReadsUsers` |
| POST | `api/users` | `IIdentityExposureUsers.CreateAsync` | `IdentityExposureUsersTests.Create_PostsArrayOfUsers` |
| GET | `api/users/{id}` | `IIdentityExposureUsers.GetAsync` | `IdentityExposureUsersTests.Get_SendsIdAndReadsUser` |
| PATCH | `api/users/{id}` | `IIdentityExposureUsers.UpdateAsync` | `IdentityExposureUsersTests.Update_PatchesOnlyTheGivenFields` |
| DELETE | `api/users/{id}` | `IIdentityExposureUsers.DeleteAsync` | `IdentityExposureUsersTests.Delete_SendsDelete` |
| PUT | `api/users/{id}/roles` | `IIdentityExposureUsers.SetRolesAsync` | `IdentityExposureUsersTests.SetRoles_PutsRolesAndReadsThem` |
| PATCH | `api/users/password` | `IIdentityExposureUsers.ChangePasswordAsync` | `IdentityExposureUsersTests.ChangePassword_PatchesPasswords` |
| GET | `api/users/whoami` | `IIdentityExposureUsers.WhoAmIAsync` | `IdentityExposureUsersTests.WhoAmI_SendsGetAndReadsCurrentUser` |
