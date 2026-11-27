# Vulnerability Management: Folders

Client: `TenableCloudClient.VulnerabilityManagement`. Source: the `vulnerability-management.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Folders`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `folders` | `IVmFolders.ListAsync` | `VmFoldersTests.List_GetsFoldersAndReadsThem` |
| POST | `folders` | `IVmFolders.CreateAsync` | `VmFoldersTests.Create_PostsNameAndReadsId` |
| PUT | `folders/{folder_id}` | `IVmFolders.UpdateAsync` | `VmFoldersTests.Update_PutsName` |
| DELETE | `folders/{folder_id}` | `IVmFolders.DeleteAsync` | `VmFoldersTests.Delete_DeletesFolder` |
