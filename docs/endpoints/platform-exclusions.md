# Tenable Platform & Settings: Exclusions

Client: `TenableCloudClient.Platform`. Source: the `tenable-platform-settings.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Exclusions`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `exclusions` | `IPlatformExclusions.ListAsync` | `PlatformExclusionsTests.List_SendsPagingAndReadsExclusions` |
| POST | `exclusions` | `IPlatformExclusions.CreateAsync` | `PlatformExclusionsTests.Create_PostsExclusion` |
| GET | `exclusions/{exclusion_id}` | `IPlatformExclusions.GetAsync` | `PlatformExclusionsTests.Get_GetsExclusionByIdOrUuid` |
| PUT | `exclusions/{exclusion_id}` | `IPlatformExclusions.UpdateAsync` | `PlatformExclusionsTests.Update_PutsExclusion` |
| DELETE | `exclusions/{exclusion_id}` | `IPlatformExclusions.DeleteAsync` | `PlatformExclusionsTests.Delete_DeletesExclusion` |
| POST | `exclusions/import` | `IPlatformExclusions.ImportAsync` | `PlatformExclusionsTests.Import_PostsFileAndReadsExclusions` |
