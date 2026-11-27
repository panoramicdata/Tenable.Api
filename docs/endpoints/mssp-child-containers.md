# MSSP: Child Containers

Client: `TenableCloudClient.Mssp`. Source: the `mssp.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Child Containers`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `mssp/accounts/childContainers/{account_uuid}/history` | `IMsspChildContainers.GetHistoryAsync` | `MsspChildContainersTests.GetHistory_ReadsChanges` |
| GET | `mssp/accounts/childContainers/{user_uuid}` | `IMsspChildContainers.ListAsync` | `MsspChildContainersTests.List_ReadsContainersOfUser` |
| POST | `mssp/accounts/mssp-child-keys` | `IMsspChildContainers.CreateKeysAsync` | `MsspChildContainersTests.CreateKeys_PostsContainerAndReadsKeys` |
