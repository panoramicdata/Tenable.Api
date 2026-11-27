# Identity Exposure: Deviances

Client: `TenableIdentityExposureClient`. Source: the `identity-exposure.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Deviances`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `api/deviances/changed` | `IIdentityExposureDeviances.ListChangedAsync` | `IdentityExposureDeviancesTests.ListChanged_SendsCursorAndReadsPage` |
| GET | `api/directories/{directoryId}/deviances/{id}` | `IIdentityExposureDeviances.GetAsync` | `IdentityExposureDeviancesTests.Get_SendsDirectoryAndIdAndReadsDeviance` |
| GET | `api/export/profiles/{profileId}/checkers/{checkerId}` | `IIdentityExposureDeviances.ExportByCheckerAsync` | `IdentityExposureDeviancesTests.ExportByChecker_SendsLanguageAndReturnsCsv` |
| GET | `api/infrastructures/{infrastructureId}/directories/{directoryId}/deviances` | `IIdentityExposureDeviances.ListAsync` | `IdentityExposureDeviancesTests.List_SendsPagingAndResolvedAndReadsDeviances` |
| GET | `api/infrastructures/{infrastructureId}/directories/{directoryId}/deviances/{id}` | `IIdentityExposureDeviances.GetByInfrastructureAsync` | `IdentityExposureDeviancesTests.GetByInfrastructure_SendsPath` |
| PATCH | `api/infrastructures/{infrastructureId}/directories/{directoryId}/deviances/{id}` | `IIdentityExposureDeviances.UpdateAsync` | `IdentityExposureDeviancesTests.Update_PatchesIgnoreUntilAndReadsDeviance` |
| POST | `api/profiles/{profileId}/checkers/{checkerId}/ad-objects/{adObjectId}/deviances` | `IIdentityExposureDeviances.SearchByAdObjectAsync` | `IdentityExposureDeviancesTests.SearchByAdObject_PostsDatesWithPagingAndIsAllowedWhenReadOnly` |
| PATCH | `api/profiles/{profileId}/checkers/{checkerId}/ad-objects/{adObjectId}/deviances` | `IIdentityExposureDeviances.IgnoreByAdObjectAsync` | `IdentityExposureDeviancesTests.IgnoreByAdObject_PatchesNullAndSendsRange` |
| POST | `api/profiles/{profileId}/checkers/{checkerId}/deviances` | `IIdentityExposureDeviances.SearchByCheckerAsync` | `IdentityExposureDeviancesTests.SearchByChecker_PostsExpressionWithCursorAndIsAllowedWhenReadOnly` |
| PATCH | `api/profiles/{profileId}/checkers/{checkerId}/deviances` | `IIdentityExposureDeviances.IgnoreByCheckerAsync` | `IdentityExposureDeviancesTests.IgnoreByChecker_PatchesDateWithoutRepeatingThePath` |
| GET | `api/profiles/{profileId}/infrastructures/{infrastructureId}/directories/{directoryId}/checkers/{checkerId}/deviances` | `IIdentityExposureDeviances.ListByCheckerAsync` | `IdentityExposureDeviancesTests.ListByChecker_SendsPaging` |
| POST | `api/profiles/{profileId}/infrastructures/{infrastructureId}/directories/{directoryId}/events/{eventId}/deviances` | `IIdentityExposureDeviances.SearchByEventAsync` | `IdentityExposureDeviancesTests.SearchByEvent_PostsCheckersAndReasonsAndIsAllowedWhenReadOnly` |
