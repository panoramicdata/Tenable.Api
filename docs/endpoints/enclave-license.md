# Enclave Security Platform: License

Client: `TenableEnclaveClient`. Source: the `enclave-security-platform.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `License`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `public/platform/ls/api/v1/license` | `IEnclaveLicense.GetAsync` | `EnclaveLicenseTests.Get_ReadsLicense` |
| PUT | `public/platform/ls/api/v1/license` | `IEnclaveLicense.UploadAsync` | `EnclaveLicenseTests.Upload_PutsFileAndIsRefusedWhenReadOnly` |
| GET | `public/platform/ls/api/v1/license/utilization` | `IEnclaveLicense.GetUtilizationAsync` | `EnclaveLicenseTests.GetUtilization_ReadsUsage` |
