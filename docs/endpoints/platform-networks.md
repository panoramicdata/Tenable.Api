# Tenable Platform & Settings: Networks

Client: `TenableCloudClient.Platform`. Source: the `tenable-platform-settings.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Networks`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `networks` | `IPlatformNetworks.ListAsync` | `PlatformNetworksTests.List_SendsOptionsAndReadsNetworks` |
| POST | `networks` | `IPlatformNetworks.CreateAsync` | `PlatformNetworksTests.CreateAndUpdate_SendNetwork` |
| GET | `networks/{network_id}` | `IPlatformNetworks.GetAsync` | `PlatformNetworksTests.GetAndDelete_AddressNetwork` |
| PUT | `networks/{network_id}` | `IPlatformNetworks.UpdateAsync` | `PlatformNetworksTests.CreateAndUpdate_SendNetwork` |
| DELETE | `networks/{network_id}` | `IPlatformNetworks.DeleteAsync` | `PlatformNetworksTests.GetAndDelete_AddressNetwork` |
| GET | `networks/{network_id}/assignable-scanners` | `IPlatformNetworks.ListAssignableScannersAsync` | `PlatformNetworksTests.ListScanners_ReadsScanners` |
| GET | `networks/{network_id}/counts/assets-not-seen-in/{num_days}` | `IPlatformNetworks.CountAssetsNotSeenAsync` | `PlatformNetworksTests.CountAssetsNotSeen_ReadsCounts` |
| GET | `networks/{network_id}/scanners` | `IPlatformNetworks.ListScannersAsync` | `PlatformNetworksTests.ListScanners_ReadsScanners` |
| POST | `networks/{network_id}/scanners` | `IPlatformNetworks.AssignScannersAsync` | `PlatformNetworksTests.AssignScanners_PostToNetwork` |
| POST | `networks/{network_id}/scanners/{scanner_uuid}` | `IPlatformNetworks.AssignScannerAsync` | `PlatformNetworksTests.AssignScanners_PostToNetwork` |
