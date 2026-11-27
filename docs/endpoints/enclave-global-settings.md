# Enclave Container Security: Global Settings

Client: `TenableEnclaveClient`. Source: the `enclave-container-security.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Global Settings`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `public/consec/api/v1/global-settings/asset-age-out` | `IEnclaveGlobalSettings.GetAssetAgeOutAsync` | `EnclaveGlobalSettingsTests.GetAssetAgeOut_ReadsSettings` |
| PATCH | `public/consec/api/v1/global-settings/asset-age-out` | `IEnclaveGlobalSettings.UpdateAssetAgeOutAsync` | `EnclaveGlobalSettingsTests.UpdateAssetAgeOut_PatchesSettingsAndRun` |
