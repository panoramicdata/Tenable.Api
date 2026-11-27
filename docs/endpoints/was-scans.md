# Web App Scanning: Scans

Client: `TenableCloudClient.WebAppScanning`. Source: the `web-app-scanning.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Scans`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `api/v3/export/{scan_id}` | | |
| POST | `api/v3/was/import` | | |
| POST | `was/v2/configs/{config_id}/scans` | | |
| POST | `was/v2/configs/{config_id}/scans/search` | | |
| GET | `was/v2/scans/{scan_id}` | | |
| PATCH | `was/v2/scans/{scan_id}` | | |
| DELETE | `was/v2/scans/{scan_id}` | | |
| GET | `was/v2/scans/{scan_id}/notes` | | |
| GET | `was/v2/scans/{scan_id}/report` | | |
| PUT | `was/v2/scans/{scan_id}/report` | | |
| POST | `was/v2/scans/{scan_id}/vulnerabilities/search` | | |
