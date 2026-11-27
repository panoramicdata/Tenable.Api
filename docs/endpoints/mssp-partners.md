# MSSP: Partners

Client: `TenableCloudClient.Mssp`. Source: the `mssp.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Partners`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `mssp/partner/details` | `IMsspPortal.GetPartnerDetailsAsync` | `MsspPortalTests.GetPartnerDetails_ReadsPartnerDistributorsAndProducts` |
