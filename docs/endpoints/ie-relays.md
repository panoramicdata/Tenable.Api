# Identity Exposure: Relays

Client: `TenableIdentityExposureClient`. Source: the `identity-exposure.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Relays`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `api/relays/linking-key` | `IIdentityExposureRelays.GetLinkingKeyAsync` | `IdentityExposureRelaysTests.GetLinkingKey_SendsGetAndReadsKey` |
