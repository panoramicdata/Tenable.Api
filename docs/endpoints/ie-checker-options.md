# Identity Exposure: Checker Options

Client: `TenableIdentityExposureClient`. Source: the `identity-exposure.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Checker Options`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `api/profiles/{profileId}/checkers/{checkerId}/checker-options` | `IIdentityExposureCheckerOptions.ListAsync` | `IdentityExposureCheckerOptionsTests.List_SendsStageAndReadsOptions` |
| POST | `api/profiles/{profileId}/checkers/{checkerId}/checker-options` | `IIdentityExposureCheckerOptions.CreateAsync` | `IdentityExposureCheckerOptionsTests.Create_PostsOptionsAndIsRefusedWhenReadOnly` |
