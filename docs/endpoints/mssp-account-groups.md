# MSSP: Account Groups

Client: `TenableCloudClient.Mssp`. Source: the `mssp.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Account Groups`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `mssp/accountGroup` | `IMsspAccountGroups.ListAsync` | `MsspAccountGroupsTests.List_ReadsGroups` |
| POST | `mssp/accountGroup` | `IMsspAccountGroups.CreateAsync` | `MsspAccountGroupsTests.Create_PostsNameAndAccounts` |
| GET | `mssp/accountGroup/{account_group_uuid}` | `IMsspAccountGroups.GetAsync` | `MsspAccountGroupsTests.Get_ReadsGroup` |
| PUT | `mssp/accountGroup/{account_group_uuid}` | `IMsspAccountGroups.UpdateAsync` | `MsspAccountGroupsTests.Update_PutsGroup` |
| DELETE | `mssp/accountGroup/{account_group_uuid}` | `IMsspAccountGroups.DeleteAsync` | `MsspAccountGroupsTests.Delete_DeletesGroup` |
