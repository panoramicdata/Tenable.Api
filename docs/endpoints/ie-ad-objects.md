# Identity Exposure: AD Objects

Client: `TenableIdentityExposureClient`. Source: the `identity-exposure.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `AD Objects`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `api/ad-objects` | `IIdentityExposureAdObjects.ListAsync` | `IdentityExposureAdObjectsTests.List_SendsGetAndReadsPage` |
| GET | `api/directories/{directoryId}/ad-objects/{id}` | `IIdentityExposureAdObjects.GetAsync` | `IdentityExposureAdObjectsTests.Get_SendsDirectoryAndIdAndReadsObject` |
| GET | `api/infrastructures/{infrastructureId}/directories/{directoryId}/ad-objects/{id}` | `IIdentityExposureAdObjects.GetByInfrastructureAsync` | `IdentityExposureAdObjectsTests.GetByInfrastructure_SendsPath` |
| GET | `api/infrastructures/{infrastructureId}/directories/{directoryId}/events/{eventId}/ad-objects/{id}` | `IIdentityExposureAdObjects.GetAtEventAsync` | `IdentityExposureAdObjectsTests.GetAtEvent_SendsPath` |
| GET | `api/infrastructures/{infrastructureId}/directories/{directoryId}/events/{eventId}/ad-objects/{id}/changes` | `IIdentityExposureAdObjects.ListChangesAsync` | `IdentityExposureAdObjectsTests.ListChanges_SendsRepeatedAttributeNamesAndReadsChanges` |
| GET | `api/profiles/{profileId}/checkers/{checkerId}/ad-objects/{id}` | `IIdentityExposureAdObjects.GetByCheckerAsync` | `IdentityExposureAdObjectsTests.GetByChecker_SendsShowIgnoredAndReadsReasons` |
| POST | `api/profiles/{profileId}/checkers/{checkerId}/ad-objects/search` | `IIdentityExposureAdObjects.SearchByCheckerAsync` | `IdentityExposureAdObjectsTests.SearchByChecker_PostsFiltersWithPagingAndIsAllowedWhenReadOnly` |
