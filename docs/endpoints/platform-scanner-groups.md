# Tenable Platform & Settings: Scanner Groups

Client: `TenableCloudClient.Platform`. Source: the `tenable-platform-settings.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Scanner Groups`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `scanner-groups` | `IPlatformScannerGroups.ListAsync` | `PlatformScannerGroupsTests.List_ReadsGroups` |
| POST | `scanner-groups` | `IPlatformScannerGroups.CreateAsync` | `PlatformScannerGroupsTests.Create_PostsGroup` |
| GET | `scanner-groups/{group_id}` | `IPlatformScannerGroups.GetAsync` | `PlatformScannerGroupsTests.Get_ReadsGroup` |
| PUT | `scanner-groups/{group_id}` | `IPlatformScannerGroups.UpdateAsync` | `PlatformScannerGroupsTests.Update_PutsNameAndReadsResult` |
| DELETE | `scanner-groups/{group_id}` | `IPlatformScannerGroups.DeleteAsync` | `PlatformScannerGroupsTests.Delete_DeletesGroup` |
| GET | `scanner-groups/{group_id}/routes` | `IPlatformScannerGroups.ListRoutesAsync` | `PlatformScannerGroupsTests.ListRoutes_ReadsRoutes` |
| PUT | `scanner-groups/{group_id}/routes` | `IPlatformScannerGroups.UpdateRoutesAsync` | `PlatformScannerGroupsTests.UpdateRoutes_PutsRoutes` |
| GET | `scanner-groups/{group_id}/scanners` | `IPlatformScannerGroups.ListScannersAsync` | `PlatformScannerGroupsTests.ListScanners_ReadsScanners` |
| POST | `scanner-groups/{group_id}/scanners/{scanner_id}` | `IPlatformScannerGroups.AddScannerAsync` | `PlatformScannerGroupsTests.AddAndRemoveScanner_PostAndDelete` |
| DELETE | `scanner-groups/{group_id}/scanners/{scanner_id}` | `IPlatformScannerGroups.RemoveScannerAsync` | `PlatformScannerGroupsTests.AddAndRemoveScanner_PostAndDelete` |
