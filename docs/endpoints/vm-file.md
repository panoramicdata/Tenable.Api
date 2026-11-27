# Vulnerability Management: File

Client: `TenableCloudClient.VulnerabilityManagement`. Source: the `vulnerability-management.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `File`).

| Method | Path | Client method | Test |
|---|---|---|---|
| POST | `file/upload` | `IVmFiles.UploadAsync` | `VmFilesTests.Upload_PostsMultipartFileAndReadsName` |
