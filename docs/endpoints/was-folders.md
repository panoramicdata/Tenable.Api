# Web App Scanning: Folders

Client: `TenableCloudClient.WebAppScanning`. Source: the `web-app-scanning.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Folders`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `was/v2/folders` | `IWasFolders.ListAsync` | `WasFoldersTests.List_ReadsFolders` |
| POST | `was/v2/folders` | `IWasFolders.CreateAsync` | `WasFoldersTests.Create_PostsName` |
| PUT | `was/v2/folders/{folder_id}` | `IWasFolders.UpdateAsync` | `WasFoldersTests.Update_PutsName` |
| DELETE | `was/v2/folders/{folder_id}` | `IWasFolders.DeleteAsync` | `WasFoldersTests.Delete_DeletesFolder` |
