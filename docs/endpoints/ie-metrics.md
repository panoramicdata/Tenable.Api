# Identity Exposure: Metrics

Client: `TenableIdentityExposureClient`. Source: the `identity-exposure.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Metrics`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `api/metrics` | `IIdentityExposureMetrics.GetAsync` | `IdentityExposureMetricsTests.Get_SendsGetAndReturnsText` |
