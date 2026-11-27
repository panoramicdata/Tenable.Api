# Enclave Container Security: Vulnerabilities

Client: `TenableEnclaveClient`. Source: the `enclave-container-security.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Vulnerabilities`).

| Method | Path | Client method | Test |
|---|---|---|---|
| POST | `public/consec/api/v1/vulns/search` | `IEnclaveVulnerabilities.SearchAsync` | `EnclaveVulnerabilitiesTests.Search_PostsQueryAndReadsVulnerabilities` |
| POST | `public/consec/api/v1/vulns/search/count` | `IEnclaveVulnerabilities.CountAsync` | `EnclaveVulnerabilitiesTests.Search_PostsQueryAndReadsVulnerabilities` |
