# Identity Exposure: Reasons

Client: `TenableIdentityExposureClient`. Source: the `identity-exposure.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Reasons`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `api/profiles/{profileId}/checkers/{checkerId}/reasons` | `IIdentityExposureReasons.ListByCheckerAsync` | `IdentityExposureReasonsTests.ListByChecker_SendsPathAndReadsReasons` |
| GET | `api/profiles/{profileId}/infrastructures/{infrastructureId}/directories/{directoryId}/events/{eventId}/reasons` | `IIdentityExposureReasons.ListByEventAsync` | `IdentityExposureReasonsTests.ListByEvent_SendsPath` |
| GET | `api/reasons` | `IIdentityExposureReasons.ListAsync` | `IdentityExposureReasonsTests.List_SendsGet` |
| GET | `api/reasons/{id}` | `IIdentityExposureReasons.GetAsync` | `IdentityExposureReasonsTests.Get_SendsIdAndReadsReason` |
