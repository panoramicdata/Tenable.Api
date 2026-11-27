# PCI ASV: Scans

Client: `TenableCloudClient.PciAsv`. Source: the `pci-asv.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Scans`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `pci-asv/scans/list` | `IPciAsvScans.ListAsync` | `PciAsvScansTests.List_SendsPagingAndReadsScans` |
