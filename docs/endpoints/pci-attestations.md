# PCI ASV: Attestations

Client: `TenableCloudClient.PciAsv`. Source: the `pci-asv.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Attestations`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `pci-asv/attestations/{attestation_uuid}/assets/list` | `IPciAsvAttestations.ListAssetsAsync` | `PciAsvAttestationsTests.ListAssets_SendsOffsetAndReadsAssets` |
| GET | `pci-asv/attestations/{attestation_uuid}/failures/undisputed/list` | `IPciAsvAttestations.ListUndisputedFailuresAsync` | `PciAsvAttestationsTests.ListUndisputedFailures_ReadsFailures` |
| GET | `pci-asv/attestations/details/{attestation_uuid}` | `IPciAsvAttestations.GetAsync` | `PciAsvAttestationsTests.Get_ReadsEveryField` |
| GET | `pci-asv/attestations/details/{attestation_uuid}/disputes` | `IPciAsvAttestations.ListDisputesAsync` | `PciAsvAttestationsTests.ListDisputes_SendsPagingAndReadsDisputes` |
| GET | `pci-asv/attestations/list` | `IPciAsvAttestations.ListAsync` | `PciAsvAttestationsTests.List_SendsStatusTypesAndPagingAndReadsAttestations` |
