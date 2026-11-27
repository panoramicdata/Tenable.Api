# Vulnerability Management: Vulnerabilities

Client: `TenableCloudClient.VulnerabilityManagement`. Source: the `vulnerability-management.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Vulnerabilities`).

| Method | Path | Client method | Test |
|---|---|---|---|
| POST | `api/v2/vulnerabilities` | `IVmVulnerabilities.ImportAsync` | `VmVulnerabilitiesTests.Import_PostsAssetsAndFindings` |
| POST | `import/vulnerabilities (deprecated)` | | |
