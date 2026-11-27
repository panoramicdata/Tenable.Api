# Identity Exposure: Directories

Client: `TenableIdentityExposureClient`. Source: the `identity-exposure.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Directories`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `api/directories` | `IIdentityExposureDirectories.ListAsync` | `IdentityExposureDirectoriesTests.List_SendsGetAndReadsDirectories` |
| POST | `api/directories` | `IIdentityExposureDirectories.CreateAsync` | `IdentityExposureDirectoriesTests.Create_PostsArrayOfDirectories` |
| GET | `api/directories/{id}` | `IIdentityExposureDirectories.GetAsync` | `IdentityExposureDirectoriesTests.Get_SendsIdAndReadsDirectory` |
| GET | `api/infrastructures/{infrastructureId}/directories` | `IIdentityExposureDirectories.ListByInfrastructureAsync` | `IdentityExposureDirectoriesTests.ListByInfrastructure_SendsPath` |
| GET | `api/infrastructures/{infrastructureId}/directories/{id}` | `IIdentityExposureDirectories.GetByInfrastructureAsync` | `IdentityExposureDirectoriesTests.GetByInfrastructure_SendsPath` |
| PATCH | `api/infrastructures/{infrastructureId}/directories/{id}` | `IIdentityExposureDirectories.UpdateAsync` | `IdentityExposureDirectoriesTests.Update_PatchesOnlyTheGivenFields` |
| DELETE | `api/infrastructures/{infrastructureId}/directories/{id}` | `IIdentityExposureDirectories.DeleteAsync` | `IdentityExposureDirectoriesTests.Delete_SendsDelete` |
