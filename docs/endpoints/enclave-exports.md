# Enclave Container Security: Exports

Client: `TenableEnclaveClient`. Source: the `enclave-container-security.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Exports`).

| Method | Path | Client method | Test |
|---|---|---|---|
| POST | `public/consec/api/v1/exports/images/layers` | `IEnclaveExports.ExportImageLayersAsync` | `EnclaveExportsTests.ExportImageLayers_PostsRequestAndReadsRows` |
| POST | `public/consec/api/v1/exports/images/packages` | `IEnclaveExports.ExportImagePackagesAsync` | `EnclaveExportsTests.ExportImagePackages_PostsRequestAndReadsRows` |
| POST | `public/consec/api/v1/exports/images/vulns` | `IEnclaveExports.ExportImageVulnerabilitiesAsync` | `EnclaveExportsTests.ExportImageVulnerabilities_PostsRequestAndReadsRows` |
| POST | `public/consec/api/v1/exports/vulns/images` | `IEnclaveExports.ExportVulnerabilityImagesAsync` | `EnclaveExportsTests.ExportVulnerabilityImages_PostsRequestAndReadsRows` |
| POST | `public/consec/api/v1/exports/vulns/layers` | `IEnclaveExports.ExportVulnerabilityLayersAsync` | `EnclaveExportsTests.ExportVulnerabilityLayers_PostsRequestAndReadsRows` |
| POST | `public/consec/api/v1/exports/vulns/packages` | `IEnclaveExports.ExportVulnerabilityPackagesAsync` | `EnclaveExportsTests.ExportVulnerabilityPackages_PostsRequestAndReadsRows` |
