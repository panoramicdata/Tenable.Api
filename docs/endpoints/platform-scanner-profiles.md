# Tenable Platform & Settings: Scanner Profiles

Client: `TenableCloudClient.Platform`. Source: the `tenable-platform-settings.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Scanner Profiles`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `scanners/request-status/{request_status_id}` | `IPlatformScannerProfiles.GetRequestStatusAsync` | `PlatformScannerProfilesTests.GetRequestStatus_ReadsStatus` |
| POST | `scanners/scanners/bulkAssignToProfile` | `IPlatformScannerProfiles.AssignAsync` | `PlatformScannerProfilesTests.Assign_PostsScanners` |
| DELETE | `scanners/scanners/bulkAssignToProfile` | `IPlatformScannerProfiles.UnassignAsync` | `PlatformScannerProfilesTests.Unassign_DeletesWithBody` |
