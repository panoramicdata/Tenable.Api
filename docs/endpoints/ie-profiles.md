# Identity Exposure: Profiles

Client: `TenableIdentityExposureClient`. Source: the `identity-exposure.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Profiles`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `api/profiles` | `IIdentityExposureProfiles.ListAsync` | `IdentityExposureProfilesTests.List_SendsGetAndReadsProfiles` |
| POST | `api/profiles` | `IIdentityExposureProfiles.CreateAsync` | `IdentityExposureProfilesTests.Create_PostsArrayOfProfiles` |
| GET | `api/profiles/{id}` | `IIdentityExposureProfiles.GetAsync` | `IdentityExposureProfilesTests.Get_SendsIdAndReadsProfile` |
| PATCH | `api/profiles/{id}` | `IIdentityExposureProfiles.UpdateAsync` | `IdentityExposureProfilesTests.Update_PatchesOnlyTheGivenFields` |
| DELETE | `api/profiles/{id}` | `IIdentityExposureProfiles.DeleteAsync` | `IdentityExposureProfilesTests.Delete_Commit_Unstage_SendTheirRequests` |
| POST | `api/profiles/{id}/commit` | `IIdentityExposureProfiles.CommitAsync` | `IdentityExposureProfilesTests.Delete_Commit_Unstage_SendTheirRequests` |
| POST | `api/profiles/{id}/unstage` | `IIdentityExposureProfiles.UnstageAsync` | `IdentityExposureProfilesTests.Delete_Commit_Unstage_SendTheirRequests` |
| POST | `api/profiles/from/{fromId}` | `IIdentityExposureProfiles.CopyAsync` | `IdentityExposureProfilesTests.Copy_PostsNameAndDirectoriesAndReadsProfile` |
