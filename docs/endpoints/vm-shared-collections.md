# Vulnerability Management: Shared Collections

Client: `TenableCloudClient.VulnerabilityManagement`. Source: the `vulnerability-management.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Shared Collections`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `shared-collections` | `IVmSharedCollections.ListAsync` | `VmSharedCollectionsTests.List_GetsCollectionsAndMapsEveryField` |
| POST | `shared-collections` | `IVmSharedCollections.CreateAsync` | `VmSharedCollectionsTests.Create_PostsCollectionAndMapsEveryField` |
| POST | `shared-collections/_byName` | `IVmSharedCollections.GetByNameAsync` | `VmSharedCollectionsTests.GetByName_PostsNameAndIsAllowedWhenReadOnly` |
| GET | `shared-collections/{shared_collection_id}` | `IVmSharedCollections.GetAsync` | `VmSharedCollectionsTests.Get_GetsCollection` |
| PUT | `shared-collections/{shared_collection_id}` | `IVmSharedCollections.UpdateAsync` | `VmSharedCollectionsTests.Update_PutsCollection` |
| DELETE | `shared-collections/{shared_collection_id}` | `IVmSharedCollections.DeleteAsync` | `VmSharedCollectionsTests.Delete_DeletesCollection` |
| GET | `shared-collections/{shared_collection_id}/scan-configs` | `IVmSharedCollections.ListScanConfigsAsync` | `VmSharedCollectionsTests.ListScanConfigs_SendsPagingAndMapsEveryField` |
| POST | `shared-collections/{shared_collection_id}/scan-configs` | `IVmSharedCollections.AddScanConfigsAsync` | `VmSharedCollectionsTests.AddScanConfigs_PostsIds` |
| DELETE | `shared-collections/{shared_collection_id}/scan-configs` | `IVmSharedCollections.RemoveScanConfigsAsync` | `VmSharedCollectionsTests.RemoveScanConfigs_DeletesWithBody` |
| GET | `shared-collections/request-status/{request_status_id}` | `IVmSharedCollections.GetRequestStatusAsync` | `VmSharedCollectionsTests.GetRequestStatus_GetsStatusAndMapsEveryField` |
