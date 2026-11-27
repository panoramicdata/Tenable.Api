# Identity Exposure: Report Access Token

Client: `TenableIdentityExposureClient`. Source: the `identity-exposure.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Report Access Token`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `api/report-access-token` | `IIdentityExposureReportAccessToken.GetAsync` | `IdentityExposureReportAccessTokenTests.Get_SendsGetAndReadsToken` |
| POST | `api/report-access-token/refresh` | `IIdentityExposureReportAccessToken.RefreshAsync` | `IdentityExposureReportAccessTokenTests.Refresh_PostsAndReadsTheNewTokenOrNothing` |
