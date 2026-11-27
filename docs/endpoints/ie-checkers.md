# Identity Exposure: Checkers

Client: `TenableIdentityExposureClient`. Source: the `identity-exposure.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Checkers`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `api/checkers` | `IIdentityExposureCheckers.ListAsync` | `IdentityExposureCheckersTests.List_SendsGetAndReadsCheckers` |
| GET | `api/checkers/{id}` | `IIdentityExposureCheckers.GetAsync` | `IdentityExposureCheckersTests.Get_SendsIdAndReadsChecker` |
