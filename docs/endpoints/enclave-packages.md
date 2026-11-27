# Enclave Container Security: Packages

Client: `TenableEnclaveClient`. Source: the `enclave-container-security.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Packages`).

| Method | Path | Client method | Test |
|---|---|---|---|
| POST | `public/consec/api/v1/packages/search` | `IEnclavePackages.SearchAsync` | `EnclavePackagesTests.Search_PostsQueryAndReadsPackages` |
| POST | `public/consec/api/v1/packages/search/count` | `IEnclavePackages.CountAsync` | `EnclavePackagesTests.Search_PostsQueryAndReadsPackages` |
