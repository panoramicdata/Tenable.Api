# Tenable Platform & Settings: Credentials

Client: `TenableCloudClient.Platform`. Source: the `tenable-platform-settings.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Credentials`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `credentials` | `IPlatformCredentials.ListAsync` | `PlatformCredentialsTests.List_SendsOptionsAndReadsCredentials` |
| POST | `credentials` | `IPlatformCredentials.CreateAsync` | `PlatformCredentialsTests.Create_PostsCredentialAndReadsUuid` |
| GET | `credentials/{uuid}` | `IPlatformCredentials.GetAsync` | `PlatformCredentialsTests.Get_GetsAndReadsDetails` |
| PUT | `credentials/{uuid}` | `IPlatformCredentials.UpdateAsync` | `PlatformCredentialsTests.Update_PutsOnlyTheValuesGiven` |
| DELETE | `credentials/{uuid}` | `IPlatformCredentials.DeleteAsync` | `PlatformCredentialsTests.Delete_DeletesAndReadsResult` |
| POST | `credentials/files` | `IPlatformCredentials.UploadFileAsync` | `PlatformCredentialsTests.UploadFile_PostsFiledataWithFileType` |
| GET | `credentials/types` | `IPlatformCredentials.ListTypesAsync` | `PlatformCredentialsTests.ListTypes_GetsAndReadsTypes` |
