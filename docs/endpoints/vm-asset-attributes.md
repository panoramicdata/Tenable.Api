# Vulnerability Management: Asset Attributes

Client: `TenableCloudClient.VulnerabilityManagement`. Source: the `vulnerability-management.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Asset Attributes`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `api/v3/assets/{asset_id}/attributes` | `IVmAssetAttributes.ListForAssetAsync` | `VmAssetAttributesTests.ListForAsset_GetsValuesAndMapsEveryField` |
| PUT | `api/v3/assets/{asset_id}/attributes` | `IVmAssetAttributes.AssignAsync` | `VmAssetAttributesTests.Assign_PutsValues` |
| DELETE | `api/v3/assets/{asset_id}/attributes` | `IVmAssetAttributes.RemoveAllFromAssetAsync` | `VmAssetAttributesTests.RemoveAllFromAsset_DeletesValues` |
| PUT | `api/v3/assets/{asset_id}/attributes/{attribute_id}` | `IVmAssetAttributes.AssignValueAsync` | `VmAssetAttributesTests.AssignValue_PutsValue` |
| DELETE | `api/v3/assets/{asset_id}/attributes/{attribute_id}` | `IVmAssetAttributes.RemoveFromAssetAsync` | `VmAssetAttributesTests.RemoveFromAsset_DeletesValue` |
| GET | `api/v3/assets/attributes` | `IVmAssetAttributes.ListAsync` | `VmAssetAttributesTests.List_GetsAttributesAndMapsEveryField` |
| POST | `api/v3/assets/attributes` | `IVmAssetAttributes.CreateAsync` | `VmAssetAttributesTests.Create_PostsDefinitions` |
| PUT | `api/v3/assets/attributes/{attribute_id}` | `IVmAssetAttributes.UpdateAsync` | `VmAssetAttributesTests.Update_PutsDescription` |
| DELETE | `api/v3/assets/attributes/{attribute_id}` | `IVmAssetAttributes.DeleteAsync` | `VmAssetAttributesTests.Delete_DeletesAttribute` |
