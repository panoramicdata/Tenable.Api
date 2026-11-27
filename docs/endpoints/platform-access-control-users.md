# Tenable Platform & Settings: Access Control (Users)

Client: `TenableCloudClient.Platform`. Source: the `tenable-platform-settings.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Access Control (Users)`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `access-control/v1/users/{user_uuid}/roles` | `IPlatformUsers.GetRolesAsync` | `PlatformUsersTests.GetRoles_GetsAndReadsRole` |
| PUT | `access-control/v1/users/{user_uuid}/roles` | `IPlatformUsers.UpdateRolesAsync` | `PlatformUsersTests.UpdateRoles_PutsRole` |
| GET | `users` | `IPlatformUsers.ListAsync` | `PlatformUsersTests.List_SendsWithRolesAndReadsUsers` |
| POST | `users` | `IPlatformUsers.CreateAsync` | `PlatformUsersTests.Create_PostsUser` |
| GET | `users/{user_id}` | `IPlatformUsers.GetAsync` | `PlatformUsersTests.Get_GetsUser` |
| PUT | `users/{user_id}` | `IPlatformUsers.UpdateAsync` | `PlatformUsersTests.Update_PutsOnlyTheValuesGiven` |
| DELETE | `users/{user_id}` | `IPlatformUsers.DeleteAsync` | `PlatformUsersTests.Delete_SendsSuccessorWhenGiven` |
| GET | `users/{user_id}/authorizations` | `IPlatformUsers.GetAuthorizationsAsync` | `PlatformUsersTests.GetAuthorizations_GetsAndReadsMethods` |
| PUT | `users/{user_id}/authorizations` | `IPlatformUsers.UpdateAuthorizationsAsync` | `PlatformUsersTests.UpdateAuthorizations_PutsMethods` |
| PUT | `users/{user_id}/enabled` | `IPlatformUsers.SetEnabledAsync` | `PlatformUsersTests.SetEnabled_PutsFlagAndReadsUser` |
| PUT | `users/{user_id}/keys` | `IPlatformUsers.GenerateKeysAsync` | `PlatformUsersTests.GenerateKeys_PutsAndReadsKeys` |
| PUT | `users/{user_id}/two-factor` | `IPlatformUsers.UpdateTwoFactorAsync` | `PlatformUsersTests.UpdateTwoFactor_PutsSettings` |
| POST | `users/{user_id}/two-factor/send-verification` | `IPlatformUsers.SendVerificationAsync` | `PlatformUsersTests.SendVerification_PostsPhone` |
| POST | `users/{user_id}/two-factor/verify-code` | `IPlatformUsers.VerifyCodeAsync` | `PlatformUsersTests.VerifyCode_PostsCode` |
| PUT | `users/{user_uuid}/chpasswd` | `IPlatformUsers.ChangePasswordAsync` | `PlatformUsersTests.ChangePassword_PutsPassword` |
