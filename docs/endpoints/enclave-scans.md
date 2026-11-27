# Enclave Container Security: Scans

Client: `TenableEnclaveClient`. Source: the `enclave-container-security.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Scans`).

| Method | Path | Client method | Test |
|---|---|---|---|
| POST | `public/consec/api/v1/scans` | `IEnclaveScans.CreateAsync` | `EnclaveScansTests.Create_PostsScanAndRun` |
| GET | `public/consec/api/v1/scans/{id}` | `IEnclaveScans.GetAsync` | `EnclaveScansTests.Get_ReadsScan` |
| PUT | `public/consec/api/v1/scans/{id}` | `IEnclaveScans.UpdateAsync` | `EnclaveScansTests.Update_PutsScan` |
| DELETE | `public/consec/api/v1/scans/{id}` | `IEnclaveScans.DeleteAsync` | `EnclaveScansTests.Delete_DeletesScan` |
| PUT | `public/consec/api/v1/scans/{id}/run` | `IEnclaveScans.RunAsync` | `EnclaveScansTests.RunAndStop_PutToScan` |
| PUT | `public/consec/api/v1/scans/{id}/stop` | `IEnclaveScans.StopAsync` | `EnclaveScansTests.RunAndStop_PutToScan` |
| POST | `public/consec/api/v1/scans/search` | `IEnclaveScans.SearchAsync` | `EnclaveScansTests.Search_PostsQueryAndReadsScans` |
