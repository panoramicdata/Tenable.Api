# Web App Scanning: Vulnerabilities

Client: `TenableCloudClient.WebAppScanning`. Source: the `web-app-scanning.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Vulnerabilities`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `was/v2/vulnerabilities/{vuln_id}` | `IWasVulnerabilities.GetAsync` | `WasVulnerabilitiesTests.Get_ReadsVulnerability` |
| POST | `was/v2/vulnerabilities/search` | `IWasVulnerabilities.SearchAsync` | `WasVulnerabilitiesTests.Search_PostsFilterAndIsAllowedWhenReadOnly` |
