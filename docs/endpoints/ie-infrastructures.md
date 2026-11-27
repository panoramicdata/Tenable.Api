# Identity Exposure: Infrastructures

Client: `TenableIdentityExposureClient`. Source: the `identity-exposure.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Infrastructures`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `api/infrastructures` | `IIdentityExposureInfrastructures.ListAsync` | `IdentityExposureInfrastructuresTests.List_SendsGetAndReadsInfrastructures` |
| POST | `api/infrastructures` | `IIdentityExposureInfrastructures.CreateAsync` | `IdentityExposureInfrastructuresTests.Create_PostsArrayWithCredentials` |
| GET | `api/infrastructures/{id}` | `IIdentityExposureInfrastructures.GetAsync` | `IdentityExposureInfrastructuresTests.Get_SendsIdAndReadsInfrastructure` |
| PATCH | `api/infrastructures/{id}` | `IIdentityExposureInfrastructures.UpdateAsync` | `IdentityExposureInfrastructuresTests.Update_PatchesOnlyTheGivenFields` |
| DELETE | `api/infrastructures/{id}` | `IIdentityExposureInfrastructures.DeleteAsync` | `IdentityExposureInfrastructuresTests.Delete_SendsDelete` |
