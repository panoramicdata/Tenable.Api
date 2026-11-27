# MSSP: Resource Links

Client: `TenableCloudClient.Mssp`. Source: the `mssp.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Resource Links`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `mssp/resourcelink/account/{account_uuid}` | `IMsspResourceLinks.ListAsync` | `MsspResourceLinksTests.List_ReadsLinks` |
| POST | `mssp/resourcelink/account/{account_uuid}` | `IMsspResourceLinks.SetAsync` | `MsspResourceLinksTests.Set_PostsArrayAndReadsOutcome` |
| POST | `mssp/resourcelink/addBulk` | `IMsspResourceLinks.AddBulkAsync` | `MsspResourceLinksTests.AddBulk_PostsContainersAndLinks` |
