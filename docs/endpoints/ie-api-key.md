# Identity Exposure: API Key

Client: `TenableIdentityExposureClient`. Source: the `identity-exposure.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `API Key`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `api/api-key` | `IIdentityExposureApiKey.GetAsync` | `IdentityExposureApiKeyTests.Get_SendsGetAndReadsKey` |
| POST | `api/api-key` | `IIdentityExposureApiKey.RegenerateAsync` | `IdentityExposureApiKeyTests.Regenerate_PostsWithoutBodyAndReadsNewKey` |
