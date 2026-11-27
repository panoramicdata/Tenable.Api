# Enclave Container Security: Scanners

Client: `TenableEnclaveClient`. Source: the `enclave-container-security.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Scanners`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `public/consec/api/v1/scanJobs/{scanner_id}` | `IEnclaveScanners.ListJobsAsync` | `EnclaveScannersTests.ListJobs_ReadsScanIds` |
| POST | `public/consec/api/v1/scanners` | `IEnclaveScanners.CreateAsync` | `EnclaveScannersTests.Create_PostsScanner` |
| PATCH | `public/consec/api/v1/scanners/{scanner_id}` | `IEnclaveScanners.UpdateAsync` | `EnclaveScannersTests.Update_PatchesScanner` |
| DELETE | `public/consec/api/v1/scanners/{scanner_id}` | `IEnclaveScanners.DeleteAsync` | `EnclaveScannersTests.Delete_DeletesScanner` |
| GET | `public/consec/api/v1/scanners/{scanner_id}/download` | `IEnclaveScanners.DownloadAsync` | `EnclaveScannersTests.Download_ReturnsInstaller` |
| POST | `public/consec/api/v1/scanners/search` | `IEnclaveScanners.SearchAsync` | `EnclaveScannersTests.Search_PostsFieldsAndReadsScanners` |
