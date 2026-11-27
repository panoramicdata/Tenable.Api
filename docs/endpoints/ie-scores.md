# Identity Exposure: Scores

Client: `TenableIdentityExposureClient`. Source: the `identity-exposure.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Scores`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `api/profiles/{profileId}/scores` | `IIdentityExposureScores.ListAsync` | `IdentityExposureScoresTests.List_SendsRepeatedFiltersAndReadsScores` |
