# Identity Exposure: Topology

Client: `TenableIdentityExposureClient`. Source: the `identity-exposure.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Topology`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `api/profiles/{profileId}/topology` | `IIdentityExposureTopology.GetAsync` | `IdentityExposureTopologyTests.Get_SendsProfileAndReadsTopology` |
