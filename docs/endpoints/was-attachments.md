# Web App Scanning: Attachments

Client: `TenableCloudClient.WebAppScanning`. Source: the `web-app-scanning.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Attachments`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `was/v2/attachments/{attachment_id}` | `IWasVulnerabilities.DownloadAttachmentAsync` | `WasVulnerabilitiesTests.DownloadAttachment_ReturnsTheFile` |
