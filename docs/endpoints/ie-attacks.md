# Identity Exposure: Attacks

Client: `TenableIdentityExposureClient`. Source: the `identity-exposure.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Attacks`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `api/profiles/{profileId}/attacks` | `IIdentityExposureAttacks.ListAsync` | `IdentityExposureAttacksTests.List_SendsResourceAndFiltersAndReadsAttacks` |
| GET | `api/profiles/{profileId}/attacks/export` | `IIdentityExposureAttacks.ExportAsync` | `IdentityExposureAttacksTests.Export_SendsFiltersAndReturnsCsv` |
